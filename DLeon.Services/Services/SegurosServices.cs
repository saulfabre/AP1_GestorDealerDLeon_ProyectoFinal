using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class SegurosServices(IDbContextFactory<Contexto> contextFactory)
    : IServiceResult<Seguros, int>
{
    public async Task<Result<Seguros?>> Buscar(int seguroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await IncluirVenta(contexto.Seguros)
            .FirstOrDefaultAsync(seguro => seguro.SeguroId == seguroId);
    }

    public async Task<Result<List<Seguros>>> GetList(Expression<Func<Seguros, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await IncluirVenta(contexto.Seguros)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    private static IQueryable<Seguros> IncluirVenta(IQueryable<Seguros> query) => query
        .Include(seguro => seguro.Venta)
            .ThenInclude(venta => venta!.Detalles)
                .ThenInclude(detalle => detalle.Vehiculo)
                    .ThenInclude(vehiculo => vehiculo!.Modelo)
        .Include(seguro => seguro.Venta)
            .ThenInclude(venta => venta!.Cliente);

    public async Task<bool> Existe(int seguroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Seguros.AnyAsync(seguro => seguro.SeguroId == seguroId);
    }

    public async Task<bool> Insertar(Seguros seguro)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Seguros.Add(seguro);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Modificar(Seguros seguro)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(seguro);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int seguroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Seguros
            .Where(seguro => seguro.SeguroId == seguroId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> Guardar(Seguros seguro)
    {
        if (!await Existe(seguro.SeguroId))
        {
            return Result.Success(await Insertar(seguro));
        }
        else
        {
            return Result.Success(await Modificar(seguro));
        }
    }
}
