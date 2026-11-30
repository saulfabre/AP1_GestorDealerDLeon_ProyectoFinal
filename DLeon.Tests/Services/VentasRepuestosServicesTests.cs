using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class VentasRepuestosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly VentasRepuestosServices servicio;

    public VentasRepuestosServicesTests() => servicio = new VentasRepuestosServices(db);

    public void Dispose() => db.Dispose();

    private static VentasRepuestos NuevaVenta(int clienteId, params (Repuestos repuesto, int cantidad)[] lineas) => new()
    {
        ClienteId = clienteId,
        Fecha = DateTime.Today,
        NumeroFactura = "R-0001",
        Detalles = lineas.Select(l => new VentasRepuestosDetalles
        {
            RepuestoId = l.repuesto.RepuestoId,
            Cantidad = l.cantidad,
            Precio = l.repuesto.PrecioVenta
        }).ToList()
    };

    private async Task<int> Existencia(int repuestoId) => (await Datos.Leer<Repuestos>(db, repuestoId))!.Existencia;

    // ---------- Crear ----------

    [Fact]
    public async Task Guardar_VentaValida_RestaExistenciaYCalculaTotal()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 10));
        var venta = NuevaVenta(cliente.ClienteId, (repuesto, 3));

        Resultados.AssertCompletado(await servicio.Guardar(venta));

        Assert.Equal(7, await Existencia(repuesto.RepuestoId));
        Assert.Equal(3 * repuesto.PrecioVenta, (await servicio.Buscar(venta.VentaId)).Value!.Total);
    }

    [Fact]
    public async Task Guardar_VendeTodaLaExistencia_QuedaEnCero()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 2));

        Resultados.AssertCompletado(await servicio.Guardar(NuevaVenta(cliente.ClienteId, (repuesto, 2))));

        Assert.Equal(0, await Existencia(repuesto.RepuestoId));
    }

    [Fact]
    public async Task Guardar_CantidadMayorQueLaExistencia_NoGuardaNiRestaExistencia()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 1));

        Resultados.AssertNoCompletado(await servicio.Guardar(NuevaVenta(cliente.ClienteId, (repuesto, 5))));

        Assert.Equal(1, await Existencia(repuesto.RepuestoId));
        Assert.Empty((await servicio.GetList(v => true)).Value);
    }

    // ---------- Leer ----------

    [Fact]
    public async Task Buscar_IncluyeClienteYRepuestos()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente("María Santos"));
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());
        var venta = NuevaVenta(cliente.ClienteId, (repuesto, 1));
        await servicio.Guardar(venta);

        var encontrada = (await servicio.Buscar(venta.VentaId)).Value!;

        Assert.Equal("María Santos", encontrada.Cliente!.Nombre);
        Assert.NotNull(Assert.Single(encontrada.Detalles).Repuesto);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_PorCliente_Filtra()
    {
        var ana = await Datos.Guardar(db, Datos.Cliente("Ana"));
        var beto = await Datos.Guardar(db, Datos.Cliente("Beto"));
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 10));
        await servicio.Guardar(NuevaVenta(ana.ClienteId, (repuesto, 1)));
        await servicio.Guardar(NuevaVenta(beto.ClienteId, (repuesto, 1)));

        Assert.Single((await servicio.GetList(v => v.ClienteId == beto.ClienteId)).Value);
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Guardar_EditarCantidad_AjustaLaExistencia()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 10));
        var venta = NuevaVenta(cliente.ClienteId, (repuesto, 4));
        await servicio.Guardar(venta);                         // existencia: 6

        var edicion = NuevaVenta(cliente.ClienteId, (repuesto, 1));
        edicion.VentaId = venta.VentaId;
        Resultados.AssertCompletado(await servicio.Guardar(edicion));

        Assert.Equal(9, await Existencia(repuesto.RepuestoId)); // 10 - 1
        Assert.Equal(repuesto.PrecioVenta, (await servicio.Buscar(venta.VentaId)).Value!.Total);
    }

    [Fact]
    public async Task Guardar_EditarConMasDeLaExistencia_NoSeCompleta()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 3));
        var venta = NuevaVenta(cliente.ClienteId, (repuesto, 1));
        await servicio.Guardar(venta);                         // existencia: 2

        var edicion = NuevaVenta(cliente.ClienteId, (repuesto, 10));
        edicion.VentaId = venta.VentaId;

        Resultados.AssertNoCompletado(await servicio.Guardar(edicion));
        Assert.Equal(2, await Existencia(repuesto.RepuestoId));
    }

    // ---------- Eliminar ----------

    [Fact]
    public async Task Eliminar_VentaExistente_DevuelveLaExistencia()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 5));
        var venta = NuevaVenta(cliente.ClienteId, (repuesto, 2));
        await servicio.Guardar(venta);                         // existencia: 3

        Resultados.AssertCompletado(await servicio.Eliminar(venta.VentaId));

        Assert.False(await servicio.Existe(venta.VentaId));
        Assert.Equal(5, await Existencia(repuesto.RepuestoId));
    }

    [Fact]
    public async Task Eliminar_VentaInexistente_DevuelveError()
    {
        var resultado = await servicio.Eliminar(404);

        Assert.False(resultado.IsSuccess);
        Assert.Equal("La venta no existe.", resultado.Error.Description);
    }

    // ---------- Validaciones del modelo ----------

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_SinClienteNiFactura_DaErrores(string factura)
    {
        var venta = new VentasRepuestos { ClienteId = 0, NumeroFactura = factura };

        Assert.Contains("Seleccione un cliente.", Validacion.ErroresDe(venta, nameof(VentasRepuestos.ClienteId)));
        Assert.Contains("El número de factura es obligatorio.", Validacion.ErroresDe(venta, nameof(VentasRepuestos.NumeroFactura)));
    }

    [Fact]
    public void Validar_TotalNegativo_DaError()
    {
        var venta = new VentasRepuestos { ClienteId = 1, NumeroFactura = "R-1", Total = -1 };

        Assert.Contains("El total no puede ser negativo.", Validacion.ErroresDe(venta, nameof(VentasRepuestos.Total)));
    }

    [Fact]
    public void Validar_DetalleInvalido_DaErrores()
    {
        var detalle = new VentasRepuestosDetalles { RepuestoId = 0, Cantidad = 0, Precio = 0 };

        Assert.Contains("Seleccione un repuesto.", Validacion.ErroresDe(detalle, nameof(VentasRepuestosDetalles.RepuestoId)));
        Assert.Contains("La cantidad debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(VentasRepuestosDetalles.Cantidad)));
        Assert.Contains("El precio debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(VentasRepuestosDetalles.Precio)));
    }
}
