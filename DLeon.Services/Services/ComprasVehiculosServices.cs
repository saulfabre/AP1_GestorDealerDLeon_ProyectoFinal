using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class ComprasVehiculosServices(IDbContextFactory<Contexto> contextFactory)
    : IServiceResult<ComprasVehiculos, int>
{
    public async Task<Result<ComprasVehiculos?>> Buscar(int compraId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.ComprasVehiculos
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Detalles)
                .ThenInclude(detalle => detalle.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .FirstOrDefaultAsync(compra => compra.CompraVehiculoId == compraId);
    }

    public async Task<Result<List<ComprasVehiculos>>> GetList(
        Expression<Func<ComprasVehiculos, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.ComprasVehiculos
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Detalles)
                .ThenInclude(detalle => detalle.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result<List<Vehiculos>>> GetVehiculosDisponibles(int compraId = 0)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Vehiculos
            .Include(vehiculo => vehiculo.Modelo)
            .Where(vehiculo => (vehiculo.Estado != "Vendido"
                    || contexto.ComprasVehiculosDetalles.Any(detalle =>
                        detalle.VehiculoId == vehiculo.VehiculoId
                        && detalle.CompraVehiculoId == compraId)))
            .AsNoTracking()
            .OrderBy(vehiculo => vehiculo.Modelo!.Marca)
            .ThenBy(vehiculo => vehiculo.Modelo!.Nombre)
            .ThenBy(vehiculo => vehiculo.Ano)
            .ToListAsync();
    }

    public async Task<bool> Existe(int compraId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.ComprasVehiculos
            .AnyAsync(compra => compra.CompraVehiculoId == compraId);
    }

    public async Task<bool> Insertar(ComprasVehiculos compra)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        if (!await DetallesValidos(contexto, compra))
        {
            return false;
        }

        var ids = compra.Detalles.Select(detalle => detalle.VehiculoId).ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        foreach (var detalle in compra.Detalles)
        {
            vehiculos[detalle.VehiculoId].Cantidad += detalle.Cantidad;
        }

        compra.Total = compra.Detalles.Sum(detalle => detalle.Cantidad * detalle.Precio);
        contexto.ComprasVehiculos.Add(compra);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Modificar(ComprasVehiculos compra)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var existente = await contexto.ComprasVehiculos
            .Include(item => item.Detalles)
            .FirstOrDefaultAsync(item => item.CompraVehiculoId == compra.CompraVehiculoId);

        if (existente == null || !await DetallesValidos(contexto, compra))
        {
            return false;
        }

        var ids = existente.Detalles.Select(detalle => detalle.VehiculoId)
            .Concat(compra.Detalles.Select(detalle => detalle.VehiculoId))
            .Distinct()
            .ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        if (existente.Detalles.Any(detalle => vehiculos[detalle.VehiculoId].Cantidad < detalle.Cantidad))
        {
            return false;
        }

        foreach (var detalle in existente.Detalles)
        {
            vehiculos[detalle.VehiculoId].Cantidad -= detalle.Cantidad;
        }

        foreach (var detalle in compra.Detalles)
        {
            vehiculos[detalle.VehiculoId].Cantidad += detalle.Cantidad;
        }

        contexto.ComprasVehiculosDetalles.RemoveRange(existente.Detalles);
        existente.ProveedorId = compra.ProveedorId;
        existente.Fecha = compra.Fecha;
        existente.NumeroFactura = compra.NumeroFactura;
        existente.Observacion = compra.Observacion;
        existente.Total = compra.Detalles.Sum(detalle => detalle.Cantidad * detalle.Precio);
        existente.Detalles = compra.Detalles.Select(detalle => new ComprasVehiculosDetalles
        {
            CompraVehiculoId = existente.CompraVehiculoId,
            VehiculoId = detalle.VehiculoId,
            Cantidad = detalle.Cantidad,
            Precio = detalle.Precio
        }).ToList();

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int compraId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var compra = await contexto.ComprasVehiculos
            .Include(item => item.Detalles)
            .FirstOrDefaultAsync(item => item.CompraVehiculoId == compraId);

        if (compra == null)
        {
            return Result.Failure(new Error("CompraNoEncontrada", "La compra no existe."));
        }

        var ids = compra.Detalles.Select(detalle => detalle.VehiculoId).Distinct().ToArray();
        var vehiculos = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId))
            .ToDictionaryAsync(vehiculo => vehiculo.VehiculoId);

        if (compra.Detalles.Any(detalle => vehiculos[detalle.VehiculoId].Cantidad < detalle.Cantidad))
        {
            return Result.Failure(new Error(
                "CantidadInsuficiente",
                "No se puede eliminar la compra porque la cantidad actual de un vehículo es menor que la cantidad comprada."));
        }

        foreach (var detalle in compra.Detalles)
        {
            vehiculos[detalle.VehiculoId].Cantidad -= detalle.Cantidad;
        }

        contexto.ComprasVehiculosDetalles.RemoveRange(compra.Detalles);
        contexto.ComprasVehiculos.Remove(compra);
        return await contexto.SaveChangesAsync() > 0
            ? Result.Success(true)
            : Result.Failure(new Error("CompraNoEliminada", "No se pudo eliminar la compra."));
    }

    public async Task<Result> Guardar(ComprasVehiculos compra)
    {
        var guardada = await (await Existe(compra.CompraVehiculoId)
            ? Modificar(compra)
            : Insertar(compra));

        return guardada
            ? Result.Success(true)
            : Result.Failure(new Error("CompraNoGuardada", "No se pudo guardar la compra. Verifique los vehículos seleccionados."));
    }

    private static async Task<bool> DetallesValidos(Contexto contexto, ComprasVehiculos compra)
    {
        var ids = compra.Detalles.Select(detalle => detalle.VehiculoId).ToArray();
        if (ids.Length == 0 || ids.Distinct().Count() != ids.Length
            || compra.Detalles.Any(detalle => detalle.Cantidad < 1 || detalle.Precio <= 0))
        {
            return false;
        }

        var disponibles = await contexto.Vehiculos
            .Where(vehiculo => ids.Contains(vehiculo.VehiculoId)
                && (vehiculo.Estado != "Vendido"
                    || contexto.ComprasVehiculosDetalles.Any(detalle =>
                        detalle.VehiculoId == vehiculo.VehiculoId
                        && detalle.CompraVehiculoId == compra.CompraVehiculoId)))
            .CountAsync();

        return disponibles == ids.Length;
    }
}
