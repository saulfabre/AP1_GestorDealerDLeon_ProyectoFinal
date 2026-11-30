using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class ComprasRepuestosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly ComprasRepuestosServices servicio;

    public ComprasRepuestosServicesTests() => servicio = new ComprasRepuestosServices(db);

    public void Dispose() => db.Dispose();

    private static ComprasRepuestos NuevaCompra(int proveedorId, params (Repuestos repuesto, int cantidad, decimal precio)[] lineas) => new()
    {
        ProveedorId = proveedorId,
        Fecha = DateTime.Today,
        NumeroFactura = "B01-0001",
        Detalles = lineas.Select(l => new ComprasRepuestosDetalles
        {
            RepuestoId = l.repuesto.RepuestoId,
            Cantidad = l.cantidad,
            Precio = l.precio
        }).ToList()
    };

    private async Task<int> Existencia(int repuestoId) => (await Datos.Leer<Repuestos>(db, repuestoId))!.Existencia;

    // ---------- Crear ----------

    [Fact]
    public async Task Guardar_CompraNueva_SumaExistenciaYCalculaTotal()
    {
        var proveedor = await Datos.Guardar(db, Datos.Proveedor());
        var filtro = await Datos.Guardar(db, Datos.Repuesto("Filtro", existencia: 2));
        var bujia = await Datos.Guardar(db, Datos.Repuesto("Bujía", existencia: 0));
        var compra = NuevaCompra(proveedor.ProveedorId, (filtro, 5, 300m), (bujia, 4, 150m));

        Resultados.AssertCompletado(await servicio.Guardar(compra));

        Assert.Equal(7, await Existencia(filtro.RepuestoId));
        Assert.Equal(4, await Existencia(bujia.RepuestoId));
        Assert.Equal(5 * 300m + 4 * 150m, (await servicio.Buscar(compra.CompraId)).Value!.Total);
    }

    // ---------- Leer ----------

    [Fact]
    public async Task Buscar_IncluyeProveedorYRepuestos()
    {
        var proveedor = await Datos.Guardar(db, Datos.Proveedor("Autopartes RD"));
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());
        var compra = NuevaCompra(proveedor.ProveedorId, (repuesto, 1, 100m));
        await servicio.Guardar(compra);

        var encontrada = (await servicio.Buscar(compra.CompraId)).Value!;

        Assert.Equal("Autopartes RD", encontrada.Proveedor!.Nombre);
        Assert.NotNull(Assert.Single(encontrada.Detalles).Repuesto);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_PorFactura_Filtra()
    {
        var proveedor = await Datos.Guardar(db, Datos.Proveedor());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto());
        var otra = NuevaCompra(proveedor.ProveedorId, (repuesto, 1, 100m));
        otra.NumeroFactura = "B01-9999";
        await servicio.Guardar(NuevaCompra(proveedor.ProveedorId, (repuesto, 1, 100m)));
        await servicio.Guardar(otra);

        Assert.Single((await servicio.GetList(c => c.NumeroFactura == "B01-9999")).Value);
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Guardar_EditarCantidades_AjustaLaExistenciaPorLaDiferencia()
    {
        var proveedor = await Datos.Guardar(db, Datos.Proveedor());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 10));
        var compra = NuevaCompra(proveedor.ProveedorId, (repuesto, 5, 100m));
        await servicio.Guardar(compra);                       // existencia: 15

        var edicion = NuevaCompra(proveedor.ProveedorId, (repuesto, 2, 120m));
        edicion.CompraId = compra.CompraId;
        edicion.NumeroFactura = "B01-0002";
        Resultados.AssertCompletado(await servicio.Guardar(edicion));

        Assert.Equal(12, await Existencia(repuesto.RepuestoId)); // 10 + 2
        var guardada = (await servicio.Buscar(compra.CompraId)).Value!;
        Assert.Equal(240m, guardada.Total);
        Assert.Equal("B01-0002", guardada.NumeroFactura);
        Assert.Single(guardada.Detalles);
    }

    // ---------- Eliminar ----------

    [Fact]
    public async Task Eliminar_CompraExistente_RestaLaExistencia()
    {
        var proveedor = await Datos.Guardar(db, Datos.Proveedor());
        var repuesto = await Datos.Guardar(db, Datos.Repuesto(existencia: 3));
        var compra = NuevaCompra(proveedor.ProveedorId, (repuesto, 4, 100m));
        await servicio.Guardar(compra);                       // existencia: 7

        Resultados.AssertCompletado(await servicio.Eliminar(compra.CompraId));

        Assert.False(await servicio.Existe(compra.CompraId));
        Assert.Equal(3, await Existencia(repuesto.RepuestoId));
    }

    [Fact]
    public async Task Eliminar_CompraInexistente_DevuelveError()
    {
        var resultado = await servicio.Eliminar(404);

        Assert.False(resultado.IsSuccess);
        Assert.Equal("La compra no existe.", resultado.Error.Description);
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_CompraCompleta_NoTieneErrores()
    {
        Validacion.AssertValido(new ComprasRepuestos { ProveedorId = 1, NumeroFactura = "B01-0001" });
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_SinProveedorNiFactura_DaErrores(string factura)
    {
        var compra = new ComprasRepuestos { ProveedorId = 0, NumeroFactura = factura };

        Assert.Contains("Seleccione un proveedor.", Validacion.ErroresDe(compra, nameof(ComprasRepuestos.ProveedorId)));
        Assert.Contains("El número de factura es obligatorio.", Validacion.ErroresDe(compra, nameof(ComprasRepuestos.NumeroFactura)));
    }

    [Fact]
    public void Validar_DetalleInvalido_DaErrores()
    {
        var detalle = new ComprasRepuestosDetalles { RepuestoId = 0, Cantidad = 0, Precio = 0 };

        Assert.Contains("Seleccione un repuesto.", Validacion.ErroresDe(detalle, nameof(ComprasRepuestosDetalles.RepuestoId)));
        Assert.Contains("La cantidad debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(ComprasRepuestosDetalles.Cantidad)));
        Assert.Contains("El precio debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(ComprasRepuestosDetalles.Precio)));
    }
}
