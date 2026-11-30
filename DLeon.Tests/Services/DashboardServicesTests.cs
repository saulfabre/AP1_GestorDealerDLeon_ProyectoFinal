using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class DashboardServicesTests : IDisposable
{
    private static readonly DateTime Hoy = DateTime.Today;
    private static readonly DateOnly HoyFecha = DateOnly.FromDateTime(DateTime.Today);

    private readonly BaseDatosPrueba db = new();
    private readonly DashboardServices servicio;

    public DashboardServicesTests() => servicio = new DashboardServices(db);

    public void Dispose() => db.Dispose();

    private async Task<VentasVehiculos> VentaVehiculo(Clientes cliente, Vehiculos vehiculo, DateTime fecha, decimal total) =>
        await Datos.Guardar(db, new VentasVehiculos
        {
            ClienteId = cliente.ClienteId,
            Fecha = fecha,
            NumeroFactura = $"A-{Guid.NewGuid():N}"[..10],
            Total = total,
            Detalles = { new VentasVehiculosDetalles { VehiculoId = vehiculo.VehiculoId, Cantidad = 1, Precio = total } }
        });

    private async Task<VentasRepuestos> VentaRepuesto(Clientes cliente, Repuestos repuesto, DateTime fecha, int cantidad) =>
        await Datos.Guardar(db, new VentasRepuestos
        {
            ClienteId = cliente.ClienteId,
            Fecha = fecha,
            NumeroFactura = "R-1",
            Total = cantidad * repuesto.PrecioVenta,
            Detalles = { new VentasRepuestosDetalles { RepuestoId = repuesto.RepuestoId, Cantidad = cantidad, Precio = repuesto.PrecioVenta } }
        });

    [Fact]
    public async Task ObtenerResumen_BaseVacia_DevuelveCerosSinFallar()
    {
        var resumen = await servicio.ObtenerResumen();

        Assert.Equal(12, resumen.VentasPorMes.Count);
        Assert.All(resumen.VentasPorMes, m => Assert.Equal(0, m.Total));
        Assert.Equal(0, resumen.VehiculosDisponibles);
        Assert.Equal(0, resumen.ClientesActivos);
        Assert.Empty(resumen.VentasRecientes);
        Assert.Empty(resumen.MejoresClientes);
        Assert.Null(DashboardResumen.Variacion(resumen.MesActual.Total, resumen.MesAnterior.Total));
    }

    [Fact]
    public async Task ObtenerResumen_IngresosDelMes_SumaVehiculosYRepuestosDelMesActual()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 3);
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 20));
        await VentaVehiculo(cliente, vehiculo, Hoy, 1_000_000m);
        await VentaRepuesto(cliente, repuesto, Hoy, 2);                       // 2 x 850
        await VentaVehiculo(cliente, vehiculo, Hoy.AddMonths(-1), 500_000m);  // mes anterior

        var resumen = await servicio.ObtenerResumen();

        Assert.Equal(1_000_000m, resumen.MesActual.Vehiculos);
        Assert.Equal(1_700m, resumen.MesActual.Repuestos);
        Assert.Equal(1, resumen.MesActual.VentasVehiculos);
        Assert.Equal(1, resumen.MesActual.VentasRepuestos);
        Assert.Equal(500_000m, resumen.MesAnterior.Total);
        Assert.Equal(100.34m, Math.Round(DashboardResumen.Variacion(resumen.MesActual.Total, resumen.MesAnterior.Total)!.Value, 2));
    }

    [Fact]
    public async Task ObtenerResumen_VentasDeHaceMasDeUnAno_NoEntranEnLaSerie()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db);
        await VentaVehiculo(cliente, vehiculo, Hoy.AddMonths(-13), 900_000m);

        var resumen = await servicio.ObtenerResumen();

        Assert.Equal(0, resumen.VentasPorMes.Sum(m => m.Total));
    }

    [Fact]
    public async Task ObtenerResumen_Inventario_CuentaSoloDisponiblesConExistencia()
    {
        var modelo = await Datos.Guardar(db, Datos.Modelo("Kia", "Sportage"));
        await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 2));                     // 2 x 1,250,000
        await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 1, estado: "Inactivo"));
        await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 0, estado: "Vendido"));

        var resumen = await servicio.ObtenerResumen();

        Assert.Equal(2, resumen.VehiculosDisponibles);
        Assert.Equal(2_500_000m, resumen.ValorInventario);
        Assert.Equal(3, resumen.VehiculosTotales);
        Assert.Equal(3, resumen.InventarioPorEstado.Sum(e => e.Cantidad));
        Assert.Equal("Kia", Assert.Single(resumen.TopMarcas).Nombre);
    }

    [Fact]
    public async Task ObtenerResumen_RepuestosBajos_UsaElUmbralYOrdenaDeMenorAMayor()
    {
        await Datos.Guardar(db, Datos.Repuesto("Con stock", existencia: DashboardServices.UmbralExistenciaBaja + 1));
        await Datos.Guardar(db, Datos.Repuesto("En el límite", existencia: DashboardServices.UmbralExistenciaBaja));
        await Datos.Guardar(db, Datos.Repuesto("Agotado", existencia: 0));

        var bajos = (await servicio.ObtenerResumen()).RepuestosBajos;

        Assert.Equal(new[] { "Agotado", "En el límite" }, bajos.Select(r => r.Nombre));
    }

    [Fact]
    public async Task ObtenerResumen_Vencimientos_SoloLosVigentesDeLosProximos30Dias()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        Garantias Garantia(DateOnly fin, string estado = "Vigente") => new()
        {
            VentaVehiculoId = venta.VentaVehiculoId,
            FechaInicio = HoyFecha.AddYears(-1),
            FechaFin = fin,
            Descripcion = "Motor",
            Estado = estado
        };
        await Datos.Guardar(db, Garantia(HoyFecha.AddDays(10)));
        await Datos.Guardar(db, Garantia(HoyFecha.AddDays(45)));
        await Datos.Guardar(db, Garantia(HoyFecha.AddDays(5), "Cancelada"));

        var resumen = await servicio.ObtenerResumen();

        Assert.Equal(HoyFecha.AddDays(10), Assert.Single(resumen.Vencimientos).FechaFin);
        Assert.Equal(2, resumen.GarantiasVigentes);
    }

    [Fact]
    public async Task ObtenerResumen_MejoresClientes_OrdenadosPorMontoComprado()
    {
        var ana = await Datos.Guardar(db, Datos.Cliente("Ana"));
        var beto = await Datos.Guardar(db, Datos.Cliente("Beto"));
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 50));
        await VentaVehiculo(beto, await Datos.VehiculoEnInventario(db), Hoy, 900_000m);
        await VentaRepuesto(ana, repuesto, Hoy, 1);
        await VentaRepuesto(beto, repuesto, Hoy, 1);

        var mejores = (await servicio.ObtenerResumen()).MejoresClientes;

        Assert.Equal(new[] { "Beto", "Ana" }, mejores.Select(c => c.Nombre));
        Assert.Equal(2, mejores[0].Compras);
    }

    [Fact]
    public async Task ObtenerResumen_VentasRecientes_LaMasNuevaPrimero()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 50));
        await VentaVehiculo(cliente, await Datos.VehiculoEnInventario(db), Hoy.AddDays(-3), 1m);
        await VentaRepuesto(cliente, repuesto, Hoy, 1);

        var recientes = (await servicio.ObtenerResumen()).VentasRecientes;

        Assert.Equal(new[] { "Repuesto", "Vehículo" }, recientes.Select(v => v.Tipo));
    }
}
