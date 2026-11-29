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
            .Include(g => g.Venta)
                .ThenInclude(v => v!.Detalles)
                    .ThenInclude(d => d.Vehiculo)
                        .ThenInclude(v => v!.Modelo)
            .Include(g => g.Venta)
                .ThenInclude(v => v!.Cliente)
            .FirstOrDefaultAsync(g => g.GarantiaId == garantiaId);
    }

    public async Task<Result<List<Garantias>>> GetList(Expression<Func<Garantias, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Garantias
            .Include(g => g.Venta)
                .ThenInclude(v => v!.Detalles)
                    .ThenInclude(d => d.Vehiculo)
                        .ThenInclude(v => v!.Modelo)
            .Include(g => g.Venta)
                .ThenInclude(v => v!.Cliente)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Existe(int garantiaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Garantias
            .AnyAsync(g => g.GarantiaId == garantiaId);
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
        contexto.Update(garantia);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int garantiaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Garantias
            .Where(g => g.GarantiaId == garantiaId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> Guardar(Garantias garantia)
    {
        if (!await Existe(garantia.GarantiaId))
        {
            return Result.Success(await Insertar(garantia));
        }
        else
        {
            return Result.Success(await Modificar(garantia));
        }
    }
}
