using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class SegurosServicesTests : IDisposable
{
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(DateTime.Today);

    private readonly BaseDatosPrueba db = new();
    private readonly SegurosServices servicio;

    public SegurosServicesTests() => servicio = new SegurosServices(db);

    public void Dispose() => db.Dispose();

    private static Seguros NuevoSeguro(int ventaId, string poliza = "POL-0001") => new()
    {
        VentaId = ventaId,
        Aseguradora = "Seguros Universal",
        NumeroPoliza = poliza,
        TipoCobertura = "Full",
        FechaInicio = Hoy,
        FechaFin = Hoy.AddYears(1),
        Monto = 45_000m,
        Estado = "Vigente"
    };

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_SeguroNuevo_LoInsertaConSuMonto()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var seguro = NuevoSeguro(venta.VentaVehiculoId);

        Resultados.AssertCompletado(await servicio.Guardar(seguro));

        var guardado = (await servicio.Buscar(seguro.SeguroId)).Value!;
        Assert.Equal(45_000m, guardado.Monto);
        Assert.Equal("POL-0001", guardado.NumeroPoliza);
    }

    [Fact]
    public async Task Buscar_IncluyeVentaYCliente()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var seguro = NuevoSeguro(venta.VentaVehiculoId);
        await servicio.Guardar(seguro);

        var encontrado = (await servicio.Buscar(seguro.SeguroId)).Value!;

        Assert.Equal(venta.VentaVehiculoId, encontrado.Venta!.VentaVehiculoId);
        Assert.NotNull(encontrado.Venta.Cliente);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_PorAseguradora_Filtra()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var otro = NuevoSeguro(venta.VentaVehiculoId, "POL-0002");
        otro.Aseguradora = "Mapfre";
        await servicio.Guardar(NuevoSeguro(venta.VentaVehiculoId));
        await servicio.Guardar(otro);

        var lista = (await servicio.GetList(s => s.Aseguradora == "Mapfre")).Value;

        Assert.Equal("POL-0002", Assert.Single(lista).NumeroPoliza);
    }

    [Fact]
    public async Task Guardar_SeguroExistente_ActualizaMontoYEstado()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var seguro = NuevoSeguro(venta.VentaVehiculoId);
        await servicio.Guardar(seguro);

        seguro.Monto = 50_000m;
        seguro.Estado = "Cancelado";
        Resultados.AssertCompletado(await servicio.Guardar(seguro));

        var actualizado = (await servicio.Buscar(seguro.SeguroId)).Value!;
        Assert.Equal(50_000m, actualizado.Monto);
        Assert.Equal("Cancelado", actualizado.Estado);
    }

    [Fact]
    public async Task Eliminar_SeguroExistente_LoBorra()
    {
        var venta = await Datos.VentaVehiculoRegistrada(db);
        var seguro = NuevoSeguro(venta.VentaVehiculoId);
        await servicio.Guardar(seguro);

        Resultados.AssertCompletado(await servicio.Eliminar(seguro.SeguroId));
        Assert.False(await servicio.Existe(seguro.SeguroId));
    }

    [Fact]
    public async Task Eliminar_IdInexistente_NoSeCompleta()
    {
        Resultados.AssertNoCompletado(await servicio.Eliminar(404));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_SeguroCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(NuevoSeguro(1));
    }

    [Theory]
    [InlineData(nameof(Seguros.Aseguradora), "La aseguradora es obligatoria.")]
    [InlineData(nameof(Seguros.NumeroPoliza), "El número de póliza es obligatorio.")]
    [InlineData(nameof(Seguros.TipoCobertura), "Seleccione el tipo de cobertura.")]
    [InlineData(nameof(Seguros.Estado), "El estado es obligatorio.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var seguro = NuevoSeguro(1);
            typeof(Seguros).GetProperty(campo)!.SetValue(seguro, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(seguro, campo));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_MontoCeroONegativo_DaError(int monto)
    {
        var seguro = NuevoSeguro(1);
        seguro.Monto = monto;

        Assert.Contains("El monto debe ser mayor que cero.", Validacion.ErroresDe(seguro, nameof(Seguros.Monto)));
    }

    [Fact]
    public void Validar_SinVenta_DaError()
    {
        Assert.Contains("Seleccione una venta.", Validacion.ErroresDe(NuevoSeguro(0), nameof(Seguros.VentaId)));
    }

    [Fact]
    public void Validar_VencimientoAntesDelInicio_DaError()
    {
        var seguro = NuevoSeguro(1);
        seguro.FechaFin = seguro.FechaInicio.AddDays(-1);

        Assert.Contains("El vencimiento debe ser posterior al inicio.", Validacion.ErroresDe(seguro, nameof(Seguros.FechaFin)));
    }
}
