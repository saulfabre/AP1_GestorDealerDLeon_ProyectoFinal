using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class ProveedoresServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly ProveedoresServices servicio;

    public ProveedoresServicesTests() => servicio = new ProveedoresServices(db);

    public void Dispose() => db.Dispose();

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_ProveedorNuevo_LoInserta()
    {
        var proveedor = Datos.Proveedor();

        var resultado = await servicio.Guardar(proveedor);

        Resultados.AssertCompletado(resultado);
        Assert.True(proveedor.ProveedorId > 0);
        var guardado = (await servicio.Buscar(proveedor.ProveedorId)).Value!;
        Assert.Equal(proveedor.Nombre, guardado.Nombre);
        Assert.Equal(proveedor.RNC, guardado.RNC);
    }

    [Fact]
    public async Task Guardar_ProveedorExistente_LoActualiza()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);

        proveedor.Direccion = "Nueva dirección";
        var resultado = await servicio.Guardar(proveedor);

        Resultados.AssertCompletado(resultado);
        Assert.Equal("Nueva dirección", (await servicio.Buscar(proveedor.ProveedorId)).Value!.Direccion);
        Assert.Single((await servicio.GetList(p => true)).Value);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_FiltraPorEstado()
    {
        var inactivo = Datos.Proveedor("Inactivo SRL");
        inactivo.Activo = false;
        await servicio.Guardar(Datos.Proveedor("Activo SRL"));
        await servicio.Guardar(inactivo);

        var activos = (await servicio.GetList(p => p.Activo)).Value;

        Assert.Single(activos);
        Assert.Equal("Activo SRL", activos[0].Nombre);
    }

    [Fact]
    public async Task Eliminar_ProveedorExistente_LoBorra()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);

        Resultados.AssertCompletado(await servicio.Eliminar(proveedor.ProveedorId));
        Assert.False(await servicio.Existe(proveedor.ProveedorId));
    }

    [Fact]
    public async Task Eliminar_IdInexistente_NoSeCompleta()
    {
        Resultados.AssertNoCompletado(await servicio.Eliminar(404));
    }

    // ---------- Repuestos asociados ----------

    [Fact]
    public async Task AsociarRepuesto_Nuevo_QuedaEnLaListaDelProveedor()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());

        var asociado = await servicio.AsociarRepuesto(proveedor.ProveedorId, repuesto.RepuestoId);

        Assert.True(asociado);
        var lista = (await servicio.GetList(p => p.ProveedorId == proveedor.ProveedorId)).Value;
        Assert.Contains(lista[0].Repuestos, r => r.RepuestoId == repuesto.RepuestoId);
    }

    [Fact]
    public async Task AsociarRepuesto_YaAsociado_DevuelveFalse()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());
        await servicio.AsociarRepuesto(proveedor.ProveedorId, repuesto.RepuestoId);

        Assert.False(await servicio.AsociarRepuesto(proveedor.ProveedorId, repuesto.RepuestoId));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AsociarRepuesto_ProveedorORepuestoInexistente_DevuelveFalse(bool proveedorExiste, bool repuestoExiste)
    {
        var proveedorId = 404;
        var repuestoId = 404;
        if (proveedorExiste) proveedorId = (await Datos.Guardar(db, Datos.Proveedor())).ProveedorId;
        if (repuestoExiste) repuestoId = (await Datos.Guardar(db, Datos.Repuesto())).RepuestoId;

        Assert.False(await servicio.AsociarRepuesto(proveedorId, repuestoId));
    }

    [Fact]
    public async Task DesasociarRepuesto_Asociado_LoQuitaSinBorrarElRepuesto()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());
        await servicio.AsociarRepuesto(proveedor.ProveedorId, repuesto.RepuestoId);

        var quitado = await servicio.DesasociarRepuesto(proveedor.ProveedorId, repuesto.RepuestoId);

        Assert.True(quitado);
        Assert.Empty((await servicio.GetList(p => true)).Value[0].Repuestos);
        Assert.NotNull(await Datos.Leer<Repuestos>(db, repuesto.RepuestoId));
    }

    [Fact]
    public async Task DesasociarRepuesto_NoAsociado_DevuelveFalse()
    {
        var proveedor = Datos.Proveedor();
        await servicio.Guardar(proveedor);

        Assert.False(await servicio.DesasociarRepuesto(proveedor.ProveedorId, 404));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_CorreoVacio_EsValidoPorqueEsOpcional()
    {
        var modelo = Datos.Proveedor();
        modelo.Correo = "";

        Assert.Empty(Validacion.ErroresDe(modelo, nameof(Proveedores.Correo)));
    }

    [Fact]
    public void Validar_ProveedorCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(Datos.Proveedor());
    }

    [Theory]
    [InlineData(nameof(Proveedores.Nombre), "El nombre es obligatorio.")]
    [InlineData(nameof(Proveedores.RNC), "El RNC es obligatorio.")]
    [InlineData(nameof(Proveedores.Telefono), "El teléfono es obligatorio.")]
    [InlineData(nameof(Proveedores.Direccion), "La dirección es obligatoria.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var proveedor = Datos.Proveedor();
            typeof(Proveedores).GetProperty(campo)!.SetValue(proveedor, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(proveedor, campo));
        }
    }

    [Fact]
    public void Validar_CorreoInvalido_DaError()
    {
        var proveedor = Datos.Proveedor();
        proveedor.Correo = "no-es-correo";

        Assert.Contains("El correo no es válido.", Validacion.ErroresDe(proveedor, nameof(Proveedores.Correo)));
    }
}
