using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class ClientesServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly ClientesServices servicio;

    public ClientesServicesTests() => servicio = new ClientesServices(db);

    public void Dispose() => db.Dispose();

    // ---------- Crear ----------

    [Fact]
    public async Task Guardar_ClienteNuevo_LoInsertaYAsignaId()
    {
        var cliente = Datos.Cliente();

        var resultado = await servicio.Guardar(cliente);

        Assert.True(resultado.IsSuccess);
        Assert.True(cliente.ClienteId > 0);
        Assert.True(await servicio.Existe(cliente.ClienteId));
    }

    [Fact]
    public async Task Guardar_ClienteNuevo_ConservaTodosLosCampos()
    {
        var cliente = Datos.Cliente("Ana Rodríguez");

        await servicio.Guardar(cliente);
        var guardado = (await servicio.Buscar(cliente.ClienteId)).Value;

        Assert.NotNull(guardado);
        Assert.Equal("Ana Rodríguez", guardado.Nombre);
        Assert.Equal(cliente.Cedula, guardado.Cedula);
        Assert.Equal(cliente.Telefono, guardado.Telefono);
        Assert.Equal(cliente.Correo, guardado.Correo);
        Assert.Equal(cliente.Direccion, guardado.Direccion);
        Assert.True(guardado.Activo);
    }

    // ---------- Leer ----------

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        var resultado = await servicio.Buscar(999);

        Assert.True(resultado.IsSuccess);
        Assert.Null(resultado.Value);
    }

    [Fact]
    public async Task Existe_IdInexistente_DevuelveFalse()
    {
        Assert.False(await servicio.Existe(999));
    }

    [Fact]
    public async Task GetList_ConCriterio_DevuelveSoloLosQueCoinciden()
    {
        await servicio.Guardar(Datos.Cliente("Carlos Gómez"));
        await servicio.Guardar(Datos.Cliente("Carla Méndez"));
        await servicio.Guardar(Datos.Cliente("Pedro Díaz"));

        var resultado = await servicio.GetList(c => c.Nombre.StartsWith("Carl"));

        Assert.True(resultado.IsSuccess);
        Assert.Equal(2, resultado.Value.Count);
        Assert.All(resultado.Value, c => Assert.StartsWith("Carl", c.Nombre));
    }

    [Fact]
    public async Task GetList_SinRegistros_DevuelveListaVacia()
    {
        var resultado = await servicio.GetList(c => true);

        Assert.True(resultado.IsSuccess);
        Assert.Empty(resultado.Value);
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Guardar_ClienteExistente_ActualizaSinDuplicar()
    {
        var cliente = Datos.Cliente();
        await servicio.Guardar(cliente);

        cliente.Telefono = "829-000-1111";
        cliente.Activo = false;
        var resultado = await servicio.Guardar(cliente);

        Assert.True(resultado.IsSuccess);
        var actualizado = (await servicio.Buscar(cliente.ClienteId)).Value!;
        Assert.Equal("829-000-1111", actualizado.Telefono);
        Assert.False(actualizado.Activo);
        Assert.Single((await servicio.GetList(c => true)).Value);
    }

    // ---------- Eliminar ----------

    [Fact]
    public async Task Eliminar_ClienteExistente_LoBorra()
    {
        var cliente = Datos.Cliente();
        await servicio.Guardar(cliente);

        var resultado = await servicio.Eliminar(cliente.ClienteId);

        Assert.True(resultado.IsSuccess);
        Assert.False(await servicio.Existe(cliente.ClienteId));
    }

    [Fact]
    public async Task Eliminar_IdInexistente_NoBorraNada()
    {
        await servicio.Guardar(Datos.Cliente());

        var resultado = await servicio.Eliminar(999);

        Assert.True(resultado.IsSuccess);
        Assert.Single((await servicio.GetList(c => true)).Value);
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_CorreoVacio_EsValidoPorqueEsOpcional()
    {
        var modelo = Datos.Cliente();
        modelo.Correo = "";

        Assert.Empty(Validacion.ErroresDe(modelo, nameof(Clientes.Correo)));
    }

    [Fact]
    public void Validar_ClienteCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(Datos.Cliente());
    }

    [Theory]
    [InlineData(nameof(Clientes.Nombre), "El nombre es obligatorio.")]
    [InlineData(nameof(Clientes.Cedula), "La cédula es obligatoria.")]
    [InlineData(nameof(Clientes.Telefono), "El teléfono es obligatorio.")]
    [InlineData(nameof(Clientes.Direccion), "La dirección es obligatoria.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var cliente = Datos.Cliente();
            typeof(Clientes).GetProperty(campo)!.SetValue(cliente, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(cliente, campo));
        }
    }

    [Theory]
    [InlineData("correo-sin-arroba")]
    [InlineData("a@")]
    public void Validar_CorreoInvalido_DaError(string correo)
    {
        var cliente = Datos.Cliente();
        cliente.Correo = correo;

        Assert.Contains("El correo no es válido.", Validacion.ErroresDe(cliente, nameof(Clientes.Correo)));
    }
}
