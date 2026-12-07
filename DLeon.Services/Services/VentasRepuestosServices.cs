using System.Linq.Expressions;
using Aplicada1.Core;
using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class VentasRepuestosServices(IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<VentasRepuestos, int>
{
    public async Task<Result<VentasRepuestos?>> Buscar(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        return await contexto.VentasRepuestos
            .Include(c => c.Cliente)
            .Include(c => c.Detalles)
            .ThenInclude(d => d.Repuesto)
            .FirstOrDefaultAsync(c => c.VentaId == ventaId);
    }

    public async Task<bool> Existe(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        return await contexto.VentasRepuestos
            .AnyAsync(c => c.VentaId == ventaId);
    }

    public async Task<Result<List<VentasRepuestos>>> GetList(Expression<Func<VentasRepuestos, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        return await contexto.VentasRepuestos
            .Include(c => c.Cliente)
            .Include(c => c.Detalles)
            .ThenInclude(d => d.Repuesto)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Insertar(VentasRepuestos venta)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        foreach (var detalle in venta.Detalles)
        {
            var repuesto = await contexto.Repuestos
                .SingleAsync(r => r.RepuestoId == detalle.RepuestoId);

            if (repuesto.Existencia < detalle.Cantidad)
            {
                return false;
            }

            repuesto.Existencia -= detalle.Cantidad;
        }

        venta.Total = venta.Detalles.Sum(d => d.Cantidad * d.Precio);
        var generarFactura = string.IsNullOrWhiteSpace(venta.NumeroFactura)
            || string.Equals(venta.NumeroFactura, "Pendiente", StringComparison.OrdinalIgnoreCase);
        contexto.VentasRepuestos.Add(venta);
        await using var transaccion = await contexto.Database.BeginTransactionAsync();
        var insertada = await contexto.SaveChangesAsync() > 0;
        if (!insertada)
        {
            return false;
        }

        if (generarFactura)
        {
            var numeroFactura = $"FAC-00{venta.VentaId}";
            if (venta.NumeroFactura != numeroFactura)
            {
                venta.NumeroFactura = numeroFactura;
                if (await contexto.SaveChangesAsync() == 0)
                {
                    return false;
                }
            }
        }

        await transaccion.CommitAsync();
        return true;
    }

    public async Task<bool> Modificar(VentasRepuestos venta)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var ventaExistente = await contexto.VentasRepuestos
            .Include(c => c.Detalles)
            .FirstOrDefaultAsync(c => c.VentaId == venta.VentaId);

        if (ventaExistente == null)
        {
            return false;
        }

        foreach (var detalle in ventaExistente.Detalles.ToList())
        {
            var repuesto = await contexto.Repuestos
                .SingleAsync(r => r.RepuestoId == detalle.RepuestoId);

            repuesto.Existencia += detalle.Cantidad;
            contexto.VentasRepuestosDetalles.Remove(detalle);
        }

        foreach (var detalle in venta.Detalles)
        {
            var repuesto = await contexto.Repuestos
                .SingleAsync(r => r.RepuestoId == detalle.RepuestoId);

            if (repuesto.Existencia < detalle.Cantidad)
            {
                return false;
            }

            repuesto.Existencia -= detalle.Cantidad;

            contexto.VentasRepuestosDetalles.Add(new VentasRepuestosDetalles
            {
                VentaId = venta.VentaId,
                RepuestoId = detalle.RepuestoId,
                Cantidad = detalle.Cantidad,
                Precio = detalle.Precio
            });
        }

        ventaExistente.ClienteId = venta.ClienteId;
        ventaExistente.Fecha = venta.Fecha;
        ventaExistente.NumeroFactura = venta.NumeroFactura;
        ventaExistente.Observacion = venta.Observacion;
        ventaExistente.Total = venta.Detalles.Sum(d => d.Cantidad * d.Precio);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int ventaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var venta = await contexto.VentasRepuestos
            .Include(c => c.Detalles)
            .FirstOrDefaultAsync(c => c.VentaId == ventaId);

        if (venta == null)
        {
            return Result.Failure(new Error("VentaNoEncontrada", "La venta no existe."));
        }

        await AfectarRepuestos(venta.Detalles.ToArray(), false);
        contexto.VentasRepuestosDetalles.RemoveRange(venta.Detalles);
        contexto.VentasRepuestos.Remove(venta);

        var eliminado = await contexto.SaveChangesAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task AfectarRepuestos(VentasRepuestosDetalles[] detalles, bool op)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        foreach (var detalle in detalles)
        {
            var repuesto = await contexto.Repuestos
                .SingleAsync(r => r.RepuestoId == detalle.RepuestoId);

            if (op)
            {
                repuesto.Existencia -= detalle.Cantidad;
            }
            else
            {
                repuesto.Existencia += detalle.Cantidad;
            }
        }

        await contexto.SaveChangesAsync();
    }

    public async Task<Result> Guardar(VentasRepuestos venta)
    {
        if (!await Existe(venta.VentaId))
        {
            return Result.Success(await Insertar(venta));
        }
        else
        {
            return Result.Success(await Modificar(venta));
        }
    }
}

