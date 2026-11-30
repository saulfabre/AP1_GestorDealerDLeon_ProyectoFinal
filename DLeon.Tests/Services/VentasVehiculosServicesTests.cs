using Aplicada1.Core;
using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class VentasVehiculosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly InventarioActualizadoNotifier notificador = new();
    private readonly VentasVehiculosServices servicio;
    private int notificaciones;

    public VentasVehiculosServicesTests()
    {
        servicio = new VentasVehiculosServices(db, notificador);
        notificador.Changed += () => notificaciones++;
    }

    public void Dispose() => db.Dispose();

    private async Task<VentasVehiculos> NuevaVenta(int clienteId, params (Vehiculos vehiculo, int cantidad)[] lineas) => new()
    {
        ClienteId = clienteId,
        Fecha = DateTime.Today,
        // La página pide el número antes de guardar; el servicio lo vuelve a calcular al insertar.
        NumeroFactura = await servicio.ObtenerSiguienteNumeroFacturaAsync(),
        Detalles = lineas.Select(l => new VentasVehiculosDetalles
        {
            VehiculoId = l.vehiculo.VehiculoId,
            Cantidad = l.cantidad,
            Precio = l.vehiculo.Precio
        }).ToList()
    };

    private async Task<Vehiculos> LeerVehiculo(int id) => (await Datos.Leer<Vehiculos>(db, id))!;

    // ---------- Crear ----------

    [Fact]
    public async Task Guardar_VentaValida_DescuentaInventarioYCalculaTotal()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 3);
        var venta = await NuevaVenta(cliente.ClienteId, (vehiculo, 2));

        var resultado = await servicio.Guardar(venta);

        Resultados.AssertCompletado(resultado);
        Assert.Equal(1, (await LeerVehiculo(vehiculo.VehiculoId)).Cantidad);
        Assert.Equal(vehiculo.Precio * 2, (await servicio.Buscar(venta.VentaVehiculoId)).Value!.Total);
        Assert.Equal(1, notificaciones);
    }

    [Fact]
    public async Task Guardar_VendeLaUltimaUnidad_MarcaElVehiculoComoVendido()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 1);

        Resultados.AssertCompletado(await servicio.Guardar(await NuevaVenta(cliente.ClienteId, (vehiculo, 1))));

        var vendido = await LeerVehiculo(vehiculo.VehiculoId);
        Assert.Equal(0, vendido.Cantidad);
        Assert.Equal("Vendido", vendido.Estado);
    }

    [Fact]
    public async Task Guardar_NumerosDeFactura_SonConsecutivos()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var primero = await Datos.VehiculoEnInventario(db);
        var segundo = await Datos.VehiculoEnInventario(db);

        var ventaA = await NuevaVenta(cliente.ClienteId, (primero, 1));
        await servicio.Guardar(ventaA);
        var ventaB = await NuevaVenta(cliente.ClienteId, (segundo, 1));
        await servicio.Guardar(ventaB);

        Assert.Equal("A-00001", ventaA.NumeroFactura);
        Assert.Equal("A-00002", ventaB.NumeroFactura);
        Assert.Equal("A-00003", await servicio.ObtenerSiguienteNumeroFacturaAsync());
    }

    [Fact]
    public async Task Guardar_CantidadMayorQueLaExistencia_FallaSinTocarInventario()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 1);

        var resultado = await servicio.Guardar(await NuevaVenta(cliente.ClienteId, (vehiculo, 2)));

        Assert.False(resultado.IsSuccess);
        Assert.Equal("VentaNoGuardada", resultado.Error.Code);
        Assert.Equal(1, (await LeerVehiculo(vehiculo.VehiculoId)).Cantidad);
        Assert.Equal(0, notificaciones);
    }

    [Theory]
    [InlineData("Inactivo")]
    [InlineData("Vendido")]
    public async Task Guardar_VehiculoNoDisponible_Falla(string estado)
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var modelo = await Datos.Guardar(db, Datos.Modelo());
        var vehiculo = await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 2, estado: estado));

        Assert.False((await servicio.Guardar(await NuevaVenta(cliente.ClienteId, (vehiculo, 1)))).IsSuccess);
    }

    [Fact]
    public async Task Guardar_SinDetalles_Falla()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());

        Assert.False((await servicio.Guardar(await NuevaVenta(cliente.ClienteId))).IsSuccess);
    }

    [Fact]
    public async Task Guardar_SinCliente_Falla()
    {
        var vehiculo = await Datos.VehiculoEnInventario(db);

        Assert.False((await servicio.Guardar(await NuevaVenta(0, (vehiculo, 1)))).IsSuccess);
    }

    [Fact]
    public async Task Guardar_MismoVehiculoRepetidoEnDosLineas_Falla()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 5);

        var resultado = await servicio.Guardar(await NuevaVenta(cliente.ClienteId, (vehiculo, 1), (vehiculo, 1)));

        Assert.False(resultado.IsSuccess);
        Assert.Equal(5, (await LeerVehiculo(vehiculo.VehiculoId)).Cantidad);
    }

    [Fact]
    public async Task Guardar_VehiculoInexistente_Falla()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var fantasma = Datos.Vehiculo(modeloId: 1);
        fantasma.VehiculoId = 404;

        Assert.False((await servicio.Guardar(await NuevaVenta(cliente.ClienteId, (fantasma, 1)))).IsSuccess);
    }

    // ---------- Leer ----------

    [Fact]
    public async Task Buscar_IncluyeClienteDetallesYModelo()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente("Luis Peña"));
        var vehiculo = await Datos.VehiculoEnInventario(db);
        var venta = await NuevaVenta(cliente.ClienteId, (vehiculo, 1));
        await servicio.Guardar(venta);

        var encontrada = (await servicio.Buscar(venta.VentaVehiculoId)).Value!;

        Assert.Equal("Luis Peña", encontrada.Cliente!.Nombre);
        var detalle = Assert.Single(encontrada.Detalles);
        Assert.NotNull(detalle.Vehiculo!.Modelo);
    }

    [Fact]
    public async Task GetList_PorCliente_DevuelveSoloSusVentas()
    {
        var ana = await Datos.Guardar(db, Datos.Cliente("Ana"));
        var beto = await Datos.Guardar(db, Datos.Cliente("Beto"));
        await servicio.Guardar(await NuevaVenta(ana.ClienteId, (await Datos.VehiculoEnInventario(db), 1)));
        await servicio.Guardar(await NuevaVenta(beto.ClienteId, (await Datos.VehiculoEnInventario(db), 1)));

        var ventas = (await servicio.GetList(v => v.ClienteId == ana.ClienteId)).Value;

        Assert.Single(ventas);
    }

    [Fact]
    public async Task GetVehiculosDisponibles_ExcluyeVendidosEInactivos()
    {
        var disponible = await Datos.VehiculoEnInventario(db);
        var modelo = await Datos.Guardar(db, Datos.Modelo("Honda", "Civic"));
        await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 0, estado: "Vendido"));
        await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 2, estado: "Inactivo"));

        var lista = (await servicio.GetVehiculosDisponibles()).Value;

        Assert.Equal(disponible.VehiculoId, Assert.Single(lista).VehiculoId);
    }

    [Fact]
    public async Task GetVehiculosDisponibles_AlEditar_IncluyeLosDeEsaVenta()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 1);
        var venta = await NuevaVenta(cliente.ClienteId, (vehiculo, 1));
        await servicio.Guardar(venta);

        Assert.Empty((await servicio.GetVehiculosDisponibles()).Value);
        Assert.Single((await servicio.GetVehiculosDisponibles(venta.VentaVehiculoId)).Value);
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Guardar_EditarCantidad_DevuelveYDescuentaInventario()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 5);
        var venta = await NuevaVenta(cliente.ClienteId, (vehiculo, 3));
        await servicio.Guardar(venta);
        var factura = venta.NumeroFactura;

        var edicion = await NuevaVenta(cliente.ClienteId, (vehiculo, 1));
        edicion.VentaVehiculoId = venta.VentaVehiculoId;
        Resultados.AssertCompletado(await servicio.Guardar(edicion));

        Assert.Equal(4, (await LeerVehiculo(vehiculo.VehiculoId)).Cantidad);
        var guardada = (await servicio.Buscar(venta.VentaVehiculoId)).Value!;
        Assert.Equal(vehiculo.Precio, guardada.Total);
        Assert.Equal(factura, guardada.NumeroFactura); // la factura no cambia al editar
    }

    [Fact]
    public async Task Guardar_CambiarDeVehiculo_LiberaElAnteriorYVendeElNuevo()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var anterior = await Datos.VehiculoEnInventario(db, cantidad: 1);
        var nuevo = await Datos.VehiculoEnInventario(db, cantidad: 1);
        var venta = await NuevaVenta(cliente.ClienteId, (anterior, 1));
        await servicio.Guardar(venta);

        var edicion = await NuevaVenta(cliente.ClienteId, (nuevo, 1));
        edicion.VentaVehiculoId = venta.VentaVehiculoId;
        Resultados.AssertCompletado(await servicio.Guardar(edicion));

        var liberado = await LeerVehiculo(anterior.VehiculoId);
        Assert.Equal(1, liberado.Cantidad);
        Assert.Equal("Disponible", liberado.Estado);
        Assert.Equal("Vendido", (await LeerVehiculo(nuevo.VehiculoId)).Estado);
    }

    // ---------- Eliminar ----------

    [Fact]
    public async Task Eliminar_VentaExistente_DevuelveElInventario()
    {
        var cliente = await Datos.Guardar(db, Datos.Cliente());
        var vehiculo = await Datos.VehiculoEnInventario(db, cantidad: 1);
        var venta = await NuevaVenta(cliente.ClienteId, (vehiculo, 1));
        await servicio.Guardar(venta);

        Resultados.AssertCompletado(await servicio.Eliminar(venta.VentaVehiculoId));

        Assert.False(await servicio.Existe(venta.VentaVehiculoId));
        var devuelto = await LeerVehiculo(vehiculo.VehiculoId);
        Assert.Equal(1, devuelto.Cantidad);
        Assert.Equal("Disponible", devuelto.Estado);
    }

    [Fact]
    public async Task Eliminar_VentaInexistente_DevuelveError()
    {
        Result resultado = await servicio.Eliminar(404);

        Assert.False(resultado.IsSuccess);
        Assert.Equal("La venta no existe.", resultado.Error.Description);
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_VentaSinClienteNiFactura_DaErrores()
    {
        var venta = new VentasVehiculos { ClienteId = 0, NumeroFactura = "" };

        Assert.Contains("Seleccione un cliente.", Validacion.ErroresDe(venta, nameof(VentasVehiculos.ClienteId)));
        Assert.Contains("El número de factura es obligatorio.", Validacion.ErroresDe(venta, nameof(VentasVehiculos.NumeroFactura)));
    }

    [Fact]
    public void Validar_DetalleSinVehiculoCantidadNiPrecio_DaErrores()
    {
        var detalle = new VentasVehiculosDetalles { VehiculoId = 0, Cantidad = 0, Precio = 0 };

        Assert.Contains("Seleccione un vehículo.", Validacion.ErroresDe(detalle, nameof(VentasVehiculosDetalles.VehiculoId)));
        Assert.Contains("La cantidad debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(VentasVehiculosDetalles.Cantidad)));
        Assert.Contains("El precio debe ser mayor que cero.", Validacion.ErroresDe(detalle, nameof(VentasVehiculosDetalles.Precio)));
    }
}
