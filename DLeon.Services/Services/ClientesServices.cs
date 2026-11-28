using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class ClientesServices(IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Clientes, int>
{
    public async Task<Result<Clientes?>> Buscar(int clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .FirstOrDefaultAsync(r => r.ClienteId == clienteId);
    }

    public async Task<Result<List<Clientes>>> GetList(Expression<Func<Clientes, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Existe(int clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Clientes
            .AnyAsync(r => r.ClienteId == clienteId);
    }

    public async Task<bool> Insertar(Clientes cliente)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Clientes.Add(cliente);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Modificar(Clientes cliente)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(cliente);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int clienteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Clientes
            .Where(r => r.ClienteId == clienteId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> Guardar(Clientes cliente)
    {
        if (!await Existe(cliente.ClienteId))
        {
            return Result.Success(await Insertar(cliente));
        }
        else
        {
            return Result.Success(await Modificar(cliente));
        }
    }
}
