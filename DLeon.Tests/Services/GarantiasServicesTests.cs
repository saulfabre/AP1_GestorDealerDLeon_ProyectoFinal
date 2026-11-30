using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Tests.Services;

public sealed class GarantiasServicesTests : IDisposable
{
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(DateTime.Today);

    private readonly BaseDatosPrueba db = new();
    private readonly GarantiasServices servicio;

    public GarantiasServicesTests() => servicio = new GarantiasServices(db);

    public void Dispose() => db.Dispose();

    private static Garantias NuevaGarantia(int ventaId) => new()
    {
        VentaVehiculoId = ventaId,
        FechaInicio = Hoy,
        FechaFin = Hoy.AddYears(1),
        Descripcion = "Garantía de motor y transmisión",
        Estado = "Vigente"
    };

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_GarantiaNueva_LaInserta()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var garantia = NuevaGarantia(venta.VentaVehiculoId);

        Resultados.AssertCompletado(await servicio.Guardar(garantia));

        var guardada = (await servicio.Buscar(garantia.GarantiaId)).Value!;
        Assert.Equal(Hoy.AddYears(1), guardada.FechaFin);
        Assert.Equal("Vigente", guardada.Estado);
    }

    [Fact]
    public async Task Buscar_IncluyeVentaClienteYVehiculo()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var garantia = NuevaGarantia(venta.VentaVehiculoId);
        await servicio.Guardar(garantia);

        var encontrada = (await servicio.Buscar(garantia.GarantiaId)).Value!;

        Assert.NotNull(encontrada.Venta!.Cliente);
        Assert.NotNull(Assert.Single(encontrada.Venta.Detalles).Vehiculo!.Modelo);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_PorEstado_Filtra()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var cancelada = NuevaGarantia(venta.VentaVehiculoId);
        cancelada.Estado = "Cancelada";
        await servicio.Guardar(NuevaGarantia(venta.VentaVehiculoId));
        await servicio.Guardar(cancelada);

        Assert.Single((await servicio.GetList(g => g.Estado == "Cancelada")).Value);
    }

    [Fact]
    public async Task Guardar_GarantiaExistente_ActualizaEstadoYDescripcion()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var garantia = NuevaGarantia(venta.VentaVehiculoId);
        await servicio.Guardar(garantia);

        garantia.Estado = "Cancelada";
        garantia.Descripcion = "Cancelada a solicitud del cliente";
        Resultados.AssertCompletado(await servicio.Guardar(garantia));

        var actualizada = (await servicio.Buscar(garantia.GarantiaId)).Value!;
        Assert.Equal("Cancelada", actualizada.Estado);
        Assert.Equal("Cancelada a solicitud del cliente", actualizada.Descripcion);
    }

    [Fact]
    public async Task Eliminar_GarantiaExistente_LaBorraSinTocarLaVenta()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var garantia = NuevaGarantia(venta.VentaVehiculoId);
        await servicio.Guardar(garantia);

        Resultados.AssertCompletado(await servicio.Eliminar(garantia.GarantiaId));

        Assert.False(await servicio.Existe(garantia.GarantiaId));
        Assert.NotNull(await Datos.Leer<VentasVehiculos>(db, venta.VentaVehiculoId));
    }

    [Fact]
    public async Task Eliminar_IdInexistente_NoSeCompleta()
    {
        Resultados.AssertNoCompletado(await servicio.Eliminar(404));
    }

    [Fact]
    public async Task Guardar_VentaInexistente_LaBaseLoRechaza()
    {
        await Assert.ThrowsAnyAsync<DbUpdateException>(() => servicio.Guardar(NuevaGarantia(404)));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_GarantiaCompleta_NoTieneErrores()
    {
        Validacion.AssertValido(NuevaGarantia(1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_DescripcionYEstadoVacios_DanError(string vacio)
    {
        var garantia = NuevaGarantia(1);
        garantia.Descripcion = vacio;
        garantia.Estado = vacio;

        Assert.Contains("La descripción es obligatoria.", Validacion.ErroresDe(garantia, nameof(Garantias.Descripcion)));
        Assert.Contains("El estado es obligatorio.", Validacion.ErroresDe(garantia, nameof(Garantias.Estado)));
    }

    [Fact]
    public void Validar_SinVenta_DaError()
    {
        Assert.Contains("Seleccione una venta.", Validacion.ErroresDe(NuevaGarantia(0), nameof(Garantias.VentaVehiculoId)));
    }

    [Fact]
    public void Validar_FechaFinAntesDelInicio_DaError()
    {
        var garantia = NuevaGarantia(1);
        garantia.FechaFin = garantia.FechaInicio.AddDays(-1);

        Assert.Contains("La fecha de fin debe ser posterior al inicio.", Validacion.ErroresDe(garantia, nameof(Garantias.FechaFin)));
    }
}
