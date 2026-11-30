using DLeon.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public record VentaMensual(string Mes, decimal Vehiculos, decimal Repuestos, int VentasVehiculos, int VentasRepuestos)
{
    public int CantidadVentas => VentasVehiculos + VentasRepuestos;
    public decimal Total => Vehiculos + Repuestos;
    public decimal TicketPromedio => CantidadVentas == 0 ? 0 : Total / CantidadVentas;
}
public record ConteoItem(string Nombre, int Cantidad);
public record VentaReciente(string Tipo, string Factura, string Cliente, DateTime Fecha, decimal Total);
public record RepuestoBajo(string Nombre, string Marca, int Existencia);
public record VencimientoProximo(string Tipo, string Descripcion, DateOnly FechaFin);
public record ClienteDestacado(string Nombre, int Compras, decimal Total);

public class DashboardResumen
{
    /// <summary>Últimos 12 meses, del más antiguo al actual.</summary>
    public List<VentaMensual> VentasPorMes { get; set; } = new();

    public int VehiculosDisponibles { get; set; }
    public int VehiculosTotales { get; set; }
    public int VehiculosVendidos { get; set; }
    public decimal ValorInventario { get; set; }
    public int ClientesActivos { get; set; }
    public int RepuestosActivos { get; set; }
    public int GarantiasVigentes { get; set; }
    public int SegurosVigentes { get; set; }
    public decimal ComprasRepuestosMes { get; set; }

    public List<ConteoItem> InventarioPorEstado { get; set; } = new();
    public List<ConteoItem> TopMarcas { get; set; } = new();
    public List<ConteoItem> VentasPorTipoVehiculo { get; set; } = new();
    public List<ConteoItem> RepuestosMasVendidos { get; set; } = new();
    public List<ConteoItem> ExistenciaPorCategoria { get; set; } = new();
    public List<ClienteDestacado> MejoresClientes { get; set; } = new();
    public List<VentaReciente> VentasRecientes { get; set; } = new();
    public List<RepuestoBajo> RepuestosBajos { get; set; } = new();
    public List<VencimientoProximo> Vencimientos { get; set; } = new();

    public VentaMensual MesActual => VentasPorMes.Count > 0 ? VentasPorMes[^1] : new VentaMensual("", 0, 0, 0, 0);
    public VentaMensual MesAnterior => VentasPorMes.Count > 1 ? VentasPorMes[^2] : new VentaMensual("", 0, 0, 0, 0);

    public static decimal? Variacion(decimal actual, decimal anterior) =>
        anterior == 0 ? null : (actual - anterior) / anterior * 100;
}

public class DashboardServices(IDbContextFactory<Contexto> contextFactory)
{
    public const int UmbralExistenciaBaja = 5;
    private const int MesesSerie = 12;

    public async Task<DashboardResumen> ObtenerResumen()
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicioSerie = inicioMes.AddMonths(-(MesesSerie - 1));
        var hoyDate = DateOnly.FromDateTime(hoy);
        var limiteVencimiento = hoyDate.AddDays(30);
        var resumen = new DashboardResumen();

        // Serie mensual de ingresos y cantidad de ventas
        var ventasVeh = await contexto.VentasVehiculos.AsNoTracking()
            .Where(v => v.Fecha >= inicioSerie)
            .Select(v => new { v.Fecha, v.Total })
            .ToListAsync();
        var ventasRep = await contexto.VentasRepuestos.AsNoTracking()
            .Where(v => v.Fecha >= inicioSerie)
            .Select(v => new { v.Fecha, v.Total })
            .ToListAsync();

        var cultura = new System.Globalization.CultureInfo("es-DO");
        for (var i = 0; i < MesesSerie; i++)
        {
            var desde = inicioSerie.AddMonths(i);
            var hasta = desde.AddMonths(1);
            var veh = ventasVeh.Where(v => v.Fecha >= desde && v.Fecha < hasta).ToList();
            var rep = ventasRep.Where(v => v.Fecha >= desde && v.Fecha < hasta).ToList();
            var mes = cultura.DateTimeFormat.GetAbbreviatedMonthName(desde.Month).TrimEnd('.');
            resumen.VentasPorMes.Add(new VentaMensual(
                char.ToUpper(mes[0]) + mes[1..],
                veh.Sum(v => v.Total),
                rep.Sum(v => v.Total),
                veh.Count,
                rep.Count));
        }

        // Inventario de vehículos
        var vehiculos = await contexto.Vehiculos.AsNoTracking()
            .Select(v => new { v.Estado, v.Precio, v.Cantidad, Marca = v.Modelo!.Marca })
            .ToListAsync();
        var disponibles = vehiculos.Where(v => v.Estado == "Disponible" && v.Cantidad > 0).ToList();
        resumen.VehiculosDisponibles = disponibles.Sum(v => v.Cantidad);
        resumen.VehiculosTotales = vehiculos.Count;
        resumen.ValorInventario = disponibles.Sum(v => v.Precio * v.Cantidad);
        resumen.TopMarcas = disponibles
            .GroupBy(v => v.Marca)
            .Select(g => new ConteoItem(g.Key, g.Sum(v => v.Cantidad)))
            .OrderByDescending(c => c.Cantidad)
            .Take(5)
            .ToList();
        resumen.InventarioPorEstado = vehiculos
            .GroupBy(v => string.IsNullOrWhiteSpace(v.Estado) ? "Sin estado" : v.Estado)
            .Select(g => new ConteoItem(g.Key, g.Count()))
            .OrderByDescending(c => c.Cantidad)
            .ToList();

        // Ventas de vehículos por tipo (SUV, Sedán, ...)
        var detallesVeh = await contexto.VentasVehiculosDetalles.AsNoTracking()
            .Select(d => new { d.Cantidad, Tipo = d.Vehiculo!.Tipo })
            .ToListAsync();
        resumen.VehiculosVendidos = detallesVeh.Sum(d => d.Cantidad);
        resumen.VentasPorTipoVehiculo = detallesVeh
            .GroupBy(d => string.IsNullOrWhiteSpace(d.Tipo) ? "Otro" : d.Tipo)
            .Select(g => new ConteoItem(g.Key, g.Sum(d => d.Cantidad)))
            .OrderByDescending(c => c.Cantidad)
            .Take(6)
            .ToList();

        // Repuestos
        resumen.RepuestosMasVendidos = (await contexto.VentasRepuestosDetalles.AsNoTracking()
                .Select(d => new { d.Cantidad, Nombre = d.Repuesto!.Nombre })
                .ToListAsync())
            .GroupBy(d => d.Nombre)
            .Select(g => new ConteoItem(g.Key, g.Sum(d => d.Cantidad)))
            .OrderByDescending(c => c.Cantidad)
            .Take(5)
            .ToList();

        resumen.ExistenciaPorCategoria = (await contexto.Repuestos.AsNoTracking()
                .Where(r => r.Activo)
                .Select(r => new { r.Categoria, r.Existencia })
                .ToListAsync())
            .GroupBy(r => string.IsNullOrWhiteSpace(r.Categoria) ? "Sin categoría" : r.Categoria)
            .Select(g => new ConteoItem(g.Key, g.Sum(r => r.Existencia)))
            .OrderByDescending(c => c.Cantidad)
            .Take(6)
            .ToList();

        resumen.RepuestosActivos = await contexto.Repuestos.CountAsync(r => r.Activo);
        resumen.ComprasRepuestosMes = await contexto.ComprasRepuestos
            .Where(c => c.Fecha >= inicioMes)
            .SumAsync(c => (decimal?)c.Total) ?? 0;

        resumen.RepuestosBajos = await contexto.Repuestos.AsNoTracking()
            .Where(r => r.Activo && r.Existencia <= UmbralExistenciaBaja)
            .OrderBy(r => r.Existencia)
            .Take(6)
            .Select(r => new RepuestoBajo(r.Nombre, r.Marca, r.Existencia))
            .ToListAsync();

        // Clientes
        resumen.ClientesActivos = await contexto.Clientes.CountAsync(c => c.Activo);
        var comprasVeh = await contexto.VentasVehiculos.AsNoTracking()
            .Select(v => new { v.ClienteId, Nombre = v.Cliente!.Nombre, v.Total })
            .ToListAsync();
        var comprasRep = await contexto.VentasRepuestos.AsNoTracking()
            .Select(v => new { v.ClienteId, Nombre = v.Cliente!.Nombre, v.Total })
            .ToListAsync();
        resumen.MejoresClientes = comprasVeh.Concat(comprasRep)
            .GroupBy(c => new { c.ClienteId, c.Nombre })
            .Select(g => new ClienteDestacado(g.Key.Nombre, g.Count(), g.Sum(c => c.Total)))
            .OrderByDescending(c => c.Total)
            .Take(5)
            .ToList();

        // Garantías y seguros
        resumen.GarantiasVigentes = await contexto.Garantias
            .CountAsync(g => g.Estado == "Vigente" && g.FechaFin >= hoyDate);
        resumen.SegurosVigentes = await contexto.Seguros
            .CountAsync(s => s.Estado == "Vigente" && s.FechaFin >= hoyDate);

        var garantias = await contexto.Garantias.AsNoTracking()
            .Where(g => g.Estado == "Vigente" && g.FechaFin >= hoyDate && g.FechaFin <= limiteVencimiento)
            .Select(g => new VencimientoProximo("Garantía", "Factura " + g.Venta!.NumeroFactura, g.FechaFin))
            .ToListAsync();
        var seguros = await contexto.Seguros.AsNoTracking()
            .Where(s => s.Estado == "Vigente" && s.FechaFin >= hoyDate && s.FechaFin <= limiteVencimiento)
            .Select(s => new VencimientoProximo("Seguro", s.Aseguradora + " · " + s.NumeroPoliza, s.FechaFin))
            .ToListAsync();
        resumen.Vencimientos = garantias.Concat(seguros).OrderBy(v => v.FechaFin).Take(6).ToList();

        // Ventas recientes
        var recientesVeh = await contexto.VentasVehiculos.AsNoTracking()
            .OrderByDescending(v => v.Fecha).ThenByDescending(v => v.VentaVehiculoId)
            .Take(6)
            .Select(v => new VentaReciente("Vehículo", v.NumeroFactura, v.Cliente!.Nombre, v.Fecha, v.Total))
            .ToListAsync();
        var recientesRep = await contexto.VentasRepuestos.AsNoTracking()
            .OrderByDescending(v => v.Fecha).ThenByDescending(v => v.VentaId)
            .Take(6)
            .Select(v => new VentaReciente("Repuesto", v.NumeroFactura, v.Cliente!.Nombre, v.Fecha, v.Total))
            .ToListAsync();
        resumen.VentasRecientes = recientesVeh.Concat(recientesRep)
            .OrderByDescending(v => v.Fecha)
            .Take(6)
            .ToList();

        return resumen;
    }
}
