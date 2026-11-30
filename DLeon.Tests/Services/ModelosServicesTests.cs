using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Tests.Services;

public sealed class ModelosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly ModelosActualizadosNotifier notificador = new();
    private readonly ModelosServices servicio;
    private int notificaciones;

    public ModelosServicesTests()
    {
        servicio = new ModelosServices(db, notificador);
        notificador.Changed += () => notificaciones++;
    }

    public void Dispose() => db.Dispose();

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_ModeloNuevo_LoInsertaYNotifica()
    {
        var modelo = Datos.Modelo();

        Resultados.AssertCompletado(await servicio.Guardar(modelo));

        Assert.True(modelo.ModeloId > 0);
        Assert.Equal(1, notificaciones);
    }

    [Fact]
    public async Task Guardar_ModeloExistente_LoActualiza()
    {
        var modelo = Datos.Modelo();
        await servicio.Guardar(modelo);

        modelo.Nombre = "Corolla Cross";
        Resultados.AssertCompletado(await servicio.Guardar(modelo));

        Assert.Equal("Corolla Cross", (await servicio.Buscar(modelo.ModeloId)).Value!.Nombre);
    }

    [Fact]
    public async Task GetList_DevuelveOrdenadoPorMarcaYNombre()
    {
        await servicio.Guardar(Datos.Modelo("Toyota", "Yaris"));
        await servicio.Guardar(Datos.Modelo("Honda", "Civic"));
        await servicio.Guardar(Datos.Modelo("Toyota", "Corolla"));

        var nombres = (await servicio.GetList(m => true)).Value.Select(m => $"{m.Marca} {m.Nombre}");

        Assert.Equal(new[] { "Honda Civic", "Toyota Corolla", "Toyota Yaris" }, nombres);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task Eliminar_ModeloSinVehiculos_LoBorraYNotifica()
    {
        var modelo = Datos.Modelo();
        await servicio.Guardar(modelo);
        notificaciones = 0;

        Resultados.AssertCompletado(await servicio.Eliminar(modelo.ModeloId));

        Assert.False(await servicio.Existe(modelo.ModeloId));
        Assert.Equal(1, notificaciones);
    }

    [Fact]
    public async Task Eliminar_ModeloConVehiculos_NoLoBorra()
    {
        var vehiculo = await Datos.VehiculoEnInventario(db);
        notificaciones = 0;

        Resultados.AssertNoCompletado(await servicio.Eliminar(vehiculo.ModeloId));

        Assert.True(await servicio.Existe(vehiculo.ModeloId));
        Assert.True(await servicio.TieneRelaciones(vehiculo.ModeloId));
        Assert.Equal(0, notificaciones);
    }

    [Fact]
    public async Task CambiarActivo_DesactivaYVuelveAActivar()
    {
        var modelo = Datos.Modelo();
        await servicio.Guardar(modelo);

        Resultados.AssertCompletado(await servicio.CambiarActivo(modelo.ModeloId, false));
        Assert.False((await servicio.Buscar(modelo.ModeloId)).Value!.Activo);

        Resultados.AssertCompletado(await servicio.CambiarActivo(modelo.ModeloId, true));
        Assert.True((await servicio.Buscar(modelo.ModeloId)).Value!.Activo);
    }

    [Fact]
    public async Task CambiarActivo_IdInexistente_NoSeCompleta()
    {
        Resultados.AssertNoCompletado(await servicio.CambiarActivo(404, false));
    }

    // ---------- Duplicados ----------

    [Fact]
    public async Task ExisteNombre_MismaMarcaYNombre_DevuelveTrue()
    {
        await servicio.Guardar(Datos.Modelo("Toyota", "Corolla"));

        Assert.True(await servicio.ExisteNombre("Toyota", "Corolla"));
        Assert.False(await servicio.ExisteNombre("Toyota", "Hilux"));
    }

    [Fact]
    public async Task ExisteNombre_ExcluyendoElMismoModelo_DevuelveFalse()
    {
        var modelo = Datos.Modelo("Toyota", "Corolla");
        await servicio.Guardar(modelo);

        // Al editar, el propio modelo no cuenta como duplicado.
        Assert.False(await servicio.ExisteNombre("Toyota", "Corolla", modelo.ModeloId));
    }

    [Fact]
    public async Task Guardar_ModeloDuplicado_LaBaseLoRechaza()
    {
        await servicio.Guardar(Datos.Modelo("Toyota", "Corolla"));

        await Assert.ThrowsAnyAsync<DbUpdateException>(() => servicio.Guardar(Datos.Modelo("Toyota", "Corolla")));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_ModeloCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(Datos.Modelo());
    }

    [Theory]
    [InlineData(nameof(Modelos.Marca), "La marca es obligatoria.")]
    [InlineData(nameof(Modelos.Nombre), "El nombre del modelo es obligatorio.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var modelo = Datos.Modelo();
            typeof(Modelos).GetProperty(campo)!.SetValue(modelo, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(modelo, campo));
        }
    }

    [Fact]
    public void Validar_NombreMuyLargo_DaError()
    {
        var modelo = Datos.Modelo(nombre: new string('x', 51));

        Assert.Contains("Máximo 50 caracteres.", Validacion.ErroresDe(modelo, nameof(Modelos.Nombre)));
    }
}
