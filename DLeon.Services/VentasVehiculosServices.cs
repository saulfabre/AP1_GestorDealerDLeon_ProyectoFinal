using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class VentasVehiculosServices(
    IDbContextFactory<Contexto> contextFactory,
    InventarioActualizadoNotifier inventarioActualizado)
    : IServiceResult<VentasVehiculos, int>
{
    public async Task<string> ObtenerSiguienteNumeroFacturaAsync()
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var facturas = await contexto.VentasVehiculos
            .AsNoTracking()
            .Select(venta => venta.NumeroFactura)
            .ToListAsync();
        return SiguienteNumeroFactura(facturas);
    }

    public async Task<Result<VentasVehiculos?>> Buscar(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.VentasVehiculos
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Detalles)
                .ThenInclude(detalle => detalle.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .FirstOrDefaultAsync(venta => venta.VentaVehiculoId == ventaId);
    }

    public async Task<Result<List<VentasVehiculos>>> GetList(
        Expression<Func<VentasVehiculos, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.VentasVehiculos
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Detalles)
                .ThenInclude(detalle => detalle.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result<List<Vehiculos>>> GetVehiculosDisponibles(int ventaId = 0)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Vehiculos
            .Include(vehiculo => vehiculo.Modelo)
            .Where(vehiculo =>
                (vehiculo.Estado != "Inactivo" && vehiculo.Estado != "Vendido" && vehiculo.Cantidad > 0)
                || contexto.VentasVehiculosDetalles.Any(detalle =>
                    detalle.VehiculoId == vehiculo.VehiculoId
                    && detalle.VentaVehiculoId == ventaId))
            .AsNoTracking()
            .OrderBy(vehiculo => vehiculo.Modelo!.Marca)
            .ThenBy(vehiculo => vehiculo.Modelo!.Nombre)
            .ThenBy(vehiculo => vehiculo.Ano)
            .ToListAsync();
    }

    public async Task<bool> Existe(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.VentasVehiculos
            .AnyAsync(venta => venta.VentaVehiculoId == ventaId);
    }

    public async Task<Result> Guardar(VentasVehiculos venta)
    {
        var guardada = await (await Existe(venta.VentaVehiculoId)
            ? Modificar(venta)
            : Insertar(venta));

        if (!guardada)
        {
            return Result.Failure(new Error(
                "VentaNoGuardada",
                "No se pudo guardar la venta. Revise la existencia y el estado de los vehículos."));
        }

        inventarioActualizado.NotifyChanged();
        return Result.Success(true);
    }

    public async Task<Result> Eliminar(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var venta = await contexto.VentasVehiculos
            .Include(item => item.Detalles)
            .FirstOrDefaultAsync(item => item.VentaVehiculoId == ventaId);

        if (venta == null)
        {
            return Result.Failure(new Error("VentaNoEncontrada", "La venta no existe."));
        }

        var ids = venta.Detalles.Select(detalle => detalle.VehiculoId).Distinct().ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        foreach (var detalle in venta.Detalles)
        {
            if (!vehiculos.TryGetValue(detalle.VehiculoId, out var vehiculo))
            {
                return Result.Failure(new Error("VehiculoNoEncontrado", "No se encontró un vehículo de la venta."));
            }

            vehiculo.Cantidad += detalle.Cantidad;
            if (vehiculo.Cantidad > 0)
            {
                vehiculo.Estado = "Disponible";
            }
        }

        contexto.VentasVehiculosDetalles.RemoveRange(venta.Detalles);
        contexto.VentasVehiculos.Remove(venta);
        if (await contexto.SaveChangesAsync() == 0)
        {
            return Result.Failure(new Error("VentaNoEliminada", "No se pudo eliminar la venta."));
        }

        inventarioActualizado.NotifyChanged();
        return Result.Success(true);
    }

    private async Task<bool> Insertar(VentasVehiculos venta)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        if (!DetallesValidos(venta)) return false;
        await using var transaccion = await contexto.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        var ids = venta.Detalles.Select(detalle => detalle.VehiculoId).Distinct().ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        if (vehiculos.Count != ids.Length || venta.Detalles.Any(detalle =>
                !PuedeVender(vehiculos[detalle.VehiculoId], detalle.Cantidad)))
        {
            return false;
        }

        foreach (var detalle in venta.Detalles)
        {
            var vehiculo = vehiculos[detalle.VehiculoId];
            vehiculo.Cantidad -= detalle.Cantidad;
            if (vehiculo.Cantidad == 0) vehiculo.Estado = "Vendido";
        }

        var facturas = await contexto.VentasVehiculos
            .Select(item => item.NumeroFactura)
            .ToListAsync();
        venta.NumeroFactura = SiguienteNumeroFactura(facturas);
        venta.Total = venta.Detalles.Sum(detalle => detalle.Cantidad * detalle.Precio);
        contexto.VentasVehiculos.Add(venta);
        var guardada = await contexto.SaveChangesAsync() > 0;
        if (guardada) await transaccion.CommitAsync();
        return guardada;
    }

    private async Task<bool> Modificar(VentasVehiculos venta)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var existente = await contexto.VentasVehiculos
            .Include(item => item.Detalles)
            .FirstOrDefaultAsync(item => item.VentaVehiculoId == venta.VentaVehiculoId);

        if (existente == null || !DetallesValidos(venta)) return false;

        var ids = existente.Detalles.Select(detalle => detalle.VehiculoId)
            .Concat(venta.Detalles.Select(detalle => detalle.VehiculoId))
            .Distinct()
            .ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        if (vehiculos.Count != ids.Length) return false;

        foreach (var detalle in existente.Detalles)
        {
            var vehiculo = vehiculos[detalle.VehiculoId];
            vehiculo.Cantidad += detalle.Cantidad;
            if (vehiculo.Cantidad > 0) vehiculo.Estado = "Disponible";
        }

        if (venta.Detalles.Any(detalle =>
                !PuedeVender(vehiculos[detalle.VehiculoId], detalle.Cantidad)))
        {
            return false;
        }

        foreach (var detalle in venta.Detalles)
        {
            var vehiculo = vehiculos[detalle.VehiculoId];
            vehiculo.Cantidad -= detalle.Cantidad;
            if (vehiculo.Cantidad == 0) vehiculo.Estado = "Vendido";
        }

        contexto.VentasVehiculosDetalles.RemoveRange(existente.Detalles);
        existente.ClienteId = venta.ClienteId;
        existente.Fecha = venta.Fecha;
        existente.ArchivoFactura = venta.ArchivoFactura;
        // El número de factura queda fijo después de generarse al crear la venta.
        existente.Observacion = venta.Observacion;
        existente.Total = venta.Detalles.Sum(detalle => detalle.Cantidad * detalle.Precio);
        foreach (var detalle in venta.Detalles)
        {
            existente.Detalles.Add(new VentasVehiculosDetalles
            {
                VentaVehiculoId = existente.VentaVehiculoId,
                VehiculoId = detalle.VehiculoId,
                Cantidad = detalle.Cantidad,
                Precio = detalle.Precio
            });
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    private static bool DetallesValidos(VentasVehiculos venta) =>
        venta.ClienteId > 0
        && !string.IsNullOrWhiteSpace(venta.NumeroFactura)
        && venta.Detalles.Count > 0
        && venta.Detalles.Select(detalle => detalle.VehiculoId).Distinct().Count() == venta.Detalles.Count
        && venta.Detalles.All(detalle => detalle.VehiculoId > 0
            && detalle.Cantidad > 0
            && detalle.Precio > 0);

    private static string SiguienteNumeroFactura(IEnumerable<string> facturas)
    {
        var maximo = facturas
            .Where(factura => factura.StartsWith("A-", StringComparison.OrdinalIgnoreCase))
            .Select(factura => long.TryParse(factura.AsSpan(2), out var numero) ? numero : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"A-{maximo + 1:D5}";
    }

    private static bool PuedeVender(Vehiculos vehiculo, int cantidad) =>
        vehiculo.Estado != "Inactivo"
        && vehiculo.Estado != "Vendido"
        && cantidad > 0
        && cantidad <= vehiculo.Cantidad;
}
