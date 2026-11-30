using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Tests.Services;

public sealed class VehiculosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly InventarioActualizadoNotifier notificador = new();
    private readonly VehiculosServices servicio;
    private int notificaciones;

    public VehiculosServicesTests()
    {
        servicio = new VehiculosServices(db, notificador);
        notificador.Changed += () => notificaciones++;
    }

    public void Dispose() => db.Dispose();

    private async Task<Modelos> ModeloGuardado() => await Datos.Guardar(db, Datos.Modelo());

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_VehiculoNuevo_LoInsertaYNotifica()
    {
        var modelo = await ModeloGuardado();
        var vehiculo = Datos.Vehiculo(modelo.ModeloId, cantidad: 3);

        Resultados.AssertCompletado(await servicio.Guardar(vehiculo));

        var guardado = (await servicio.Buscar(vehiculo.VehiculoId)).Value!;
        Assert.Equal(3, guardado.Cantidad);
        Assert.Equal(1_250_000m, guardado.Precio);
        Assert.Equal(1, notificaciones);
    }

    [Fact]
    public async Task GetList_IncluyeElModelo()
    {
        var modelo = await ModeloGuardado();
        await servicio.Guardar(Datos.Vehiculo(modelo.ModeloId));

        var vehiculo = (await servicio.GetList(v => true)).Value.Single();

        Assert.NotNull(vehiculo.Modelo);
        Assert.Equal("Toyota", vehiculo.Modelo!.Marca);
    }

    [Fact]
    public async Task GetList_PorEstado_FiltraCorrectamente()
    {
        var modelo = await ModeloGuardado();
        await servicio.Guardar(Datos.Vehiculo(modelo.ModeloId));
        await servicio.Guardar(Datos.Vehiculo(modelo.ModeloId, estado: "Inactivo"));

        Assert.Single((await servicio.GetList(v => v.Estado == "Disponible")).Value);
    }

    [Fact]
    public async Task Guardar_VehiculoExistente_ActualizaPrecioYKilometraje()
    {
        var modelo = await ModeloGuardado();
        var vehiculo = Datos.Vehiculo(modelo.ModeloId);
        await servicio.Guardar(vehiculo);

        vehiculo.Precio = 1_100_000m;
        vehiculo.Kilometraje = 20_000;
        Resultados.AssertCompletado(await servicio.Guardar(vehiculo));

        var actualizado = (await servicio.Buscar(vehiculo.VehiculoId)).Value!;
        Assert.Equal(1_100_000m, actualizado.Precio);
        Assert.Equal(20_000, actualizado.Kilometraje);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task Eliminar_VehiculoDisponible_LoBorra()
    {
        var vehiculo = await Datos.VehiculoEnInventario(db);

        Resultados.AssertCompletado(await servicio.Eliminar(vehiculo.VehiculoId));
        Assert.False(await servicio.Existe(vehiculo.VehiculoId));
    }

    [Fact]
    public async Task Eliminar_VehiculoVendido_NoLoBorra()
    {
        var modelo = await ModeloGuardado();
        var vendido = await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, cantidad: 1, estado: "Vendido"));

        Resultados.AssertNoCompletado(await servicio.Eliminar(vendido.VehiculoId));
        Assert.True(await servicio.Existe(vendido.VehiculoId));
    }

    // ---------- Estado ----------

    [Fact]
    public async Task CambiarEstado_VehiculoDisponible_CambiaElEstado()
    {
        var vehiculo = await Datos.VehiculoEnInventario(db);

        Resultados.AssertCompletado(await servicio.CambiarEstado(vehiculo.VehiculoId, "Reservado"));

        Assert.Equal("Reservado", (await servicio.Buscar(vehiculo.VehiculoId)).Value!.Estado);
    }

    [Fact]
    public async Task CambiarEstado_VehiculoVendido_NoCambia()
    {
        var modelo = await ModeloGuardado();
        var vendido = await Datos.Guardar(db, Datos.Vehiculo(modelo.ModeloId, estado: "Vendido"));

        Resultados.AssertNoCompletado(await servicio.CambiarEstado(vendido.VehiculoId, "Disponible"));
        Assert.Equal("Vendido", (await servicio.Buscar(vendido.VehiculoId)).Value!.Estado);
    }

    // ---------- Matrícula única ----------

    [Fact]
    public async Task ExisteMatricula_Repetida_DevuelveTrueSalvoParaElMismoVehiculo()
    {
        var vehiculo = await Datos.VehiculoEnInventario(db);

        Assert.True(await servicio.ExisteMatricula(vehiculo.Matricula));
        Assert.False(await servicio.ExisteMatricula(vehiculo.Matricula, vehiculo.VehiculoId));
        Assert.False(await servicio.ExisteMatricula("Z999999"));
    }

    [Fact]
    public async Task Guardar_MatriculaDuplicada_LaBaseLaRechaza()
    {
        var existente = await Datos.VehiculoEnInventario(db);
        var duplicado = Datos.Vehiculo(existente.ModeloId);
        duplicado.Matricula = existente.Matricula;

        await Assert.ThrowsAnyAsync<DbUpdateException>(() => servicio.Guardar(duplicado));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_VehiculoCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(Datos.Vehiculo(modeloId: 1));
    }

    [Theory]
    [InlineData(nameof(Vehiculos.Matricula), "La matrícula es obligatoria.")]
    [InlineData(nameof(Vehiculos.Color), "El color es obligatorio.")]
    [InlineData(nameof(Vehiculos.Tipo), "El tipo de vehículo es obligatorio.")]
    [InlineData(nameof(Vehiculos.Combustible), "El tipo de combustible es obligatorio.")]
    [InlineData(nameof(Vehiculos.Transmision), "El tipo de transmisión es obligatorio.")]
    [InlineData(nameof(Vehiculos.Estado), "El estado es obligatorio.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var vehiculo = Datos.Vehiculo(modeloId: 1);
            typeof(Vehiculos).GetProperty(campo)!.SetValue(vehiculo, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(vehiculo, campo));
        }
    }

    [Fact]
    public void Validar_SinModelo_DaError()
    {
        Assert.Contains("Seleccione un modelo.", Validacion.ErroresDe(Datos.Vehiculo(modeloId: 0), nameof(Vehiculos.ModeloId)));
    }

    [Theory]
    [InlineData(1885)]
    [InlineData(2101)]
    public void Validar_AnoFueraDeRango_DaError(int ano)
    {
        var vehiculo = Datos.Vehiculo(modeloId: 1);
        vehiculo.Ano = ano;

        Assert.Contains("El año del vehículo no es válido.", Validacion.ErroresDe(vehiculo, nameof(Vehiculos.Ano)));
    }

    [Fact]
    public void Validar_PrecioCero_DaError()
    {
        var vehiculo = Datos.Vehiculo(modeloId: 1);
        vehiculo.Precio = 0;

        Assert.Contains("El precio debe ser mayor que cero.", Validacion.ErroresDe(vehiculo, nameof(Vehiculos.Precio)));
    }

    [Fact]
    public void Validar_CantidadYKilometrajeNegativos_DanError()
    {
        var vehiculo = Datos.Vehiculo(modeloId: 1);
        vehiculo.Cantidad = -1;
        vehiculo.Kilometraje = -5;

        Assert.Contains("La cantidad no puede ser negativa.", Validacion.ErroresDe(vehiculo, nameof(Vehiculos.Cantidad)));
        Assert.Contains("El kilometraje no es válido.", Validacion.ErroresDe(vehiculo, nameof(Vehiculos.Kilometraje)));
    }
}
