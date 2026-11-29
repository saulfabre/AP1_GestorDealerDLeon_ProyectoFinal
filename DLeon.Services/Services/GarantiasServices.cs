using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class GarantiasServices(IDbContextFactory<Contexto> contextFactory)
    : IServiceResult<Garantias, int>
{
    public async Task<Result<Garantias?>> Buscar(int garantiaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Garantias
            .Include(garantia => garantia.Venta)
                .ThenInclude(venta => venta!.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .Include(garantia => garantia.Venta)
                .ThenInclude(venta => venta!.Cliente)
            .FirstOrDefaultAsync(garantia => garantia.GarantiaId == garantiaId);
    }

    public async Task<Result<List<Garantias>>> GetList(Expression<Func<Garantias, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Garantias
            .Include(garantia => garantia.Venta)
                .ThenInclude(venta => venta!.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
            .Include(garantia => garantia.Venta)
                .ThenInclude(venta => venta!.Cliente)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Existe(int garantiaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Garantias
            .AnyAsync(garantia => garantia.GarantiaId == garantiaId);
    }

    public async Task<bool> Insertar(Garantias garantia)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Garantias.Add(garantia);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Modificar(Garantias garantia)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var garantiaExistente = await contexto.Garantias
            .FirstOrDefaultAsync(item => item.GarantiaId == garantia.GarantiaId);

        if (garantiaExistente == null)
        {
            return false;
        }

        garantiaExistente.VentaId = garantia.VentaId;
        garantiaExistente.FechaInicio = garantia.FechaInicio;
        garantiaExistente.FechaFin = garantia.FechaFin;
        garantiaExistente.Descripcion = garantia.Descripcion;
        garantiaExistente.Estado = garantia.Estado;
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int garantiaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Garantias
            .Where(garantia => garantia.GarantiaId == garantiaId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> Guardar(Garantias garantia)
    {
        if (!await Existe(garantia.GarantiaId))
        {
            return Result.Success(await Insertar(garantia));
        }

        return Result.Success(await Modificar(garantia));
    }
}
