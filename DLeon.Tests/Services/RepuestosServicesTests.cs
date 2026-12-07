using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;

namespace DLeon.Tests.Services;

public sealed class RepuestosServicesTests : IDisposable
{
    private readonly BaseDatosPrueba db = new();
    private readonly RepuestosServices servicio;

    public RepuestosServicesTests() => servicio = new RepuestosServices(db);

    public void Dispose() => db.Dispose();

    // ---------- CRUD ----------

    [Fact]
    public async Task Guardar_RepuestoNuevo_LoInsertaConSuPrecioYExistencia()
    {
        var repuesto = Datos.Repuesto(existencia: 7);
        repuesto.PrecioVenta = 1_499.99m;

        Resultados.AssertCompletado(await servicio.Guardar(repuesto));

        var guardado = (await servicio.Buscar(repuesto.RepuestoId)).Value!;
        // SQLite stores this test-only decimal provider value as a double; the SQL model uses cents precision.
        Assert.Equal(1_499.99m, decimal.Round(guardado.PrecioVenta, 2));
        Assert.Equal(7, guardado.Existencia);
    }

    [Fact]
    public async Task Guardar_RepuestoExistente_ActualizaPrecio()
    {
        var repuesto = Datos.Repuesto();
        await servicio.Guardar(repuesto);

        repuesto.PrecioVenta = 999m;
        Resultados.AssertCompletado(await servicio.Guardar(repuesto));

        Assert.Equal(999m, (await servicio.Buscar(repuesto.RepuestoId)).Value!.PrecioVenta);
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null((await servicio.Buscar(404)).Value);
    }

    [Fact]
    public async Task GetList_PorCategoria_DevuelveSoloEsaCategoria()
    {
        var bujia = Datos.Repuesto("Bujía");
        bujia.Categoria = "Encendido";
        await servicio.Guardar(Datos.Repuesto("Filtro de aire"));
        await servicio.Guardar(bujia);

        var lista = (await servicio.GetList(r => r.Categoria == "Encendido")).Value;

        Assert.Single(lista);
        Assert.Equal("Bujía", lista[0].Nombre);
    }

    [Fact]
    public async Task Eliminar_RepuestoExistente_LoBorra()
    {
        var repuesto = Datos.Repuesto();
        await servicio.Guardar(repuesto);

        Resultados.AssertCompletado(await servicio.Eliminar(repuesto.RepuestoId));
        Assert.False(await servicio.Existe(repuesto.RepuestoId));
    }

    [Fact]
    public async Task Eliminar_IdInexistente_NoSeCompleta()
    {
        Resultados.AssertNoCompletado(await servicio.Eliminar(404));
    }

    // ---------- Validaciones del modelo ----------

    [Fact]
    public void Validar_RepuestoCompleto_NoTieneErrores()
    {
        Validacion.AssertValido(Datos.Repuesto());
    }

    [Theory]
    [InlineData(nameof(Repuestos.Nombre), "El nombre es obligatorio.")]
    [InlineData(nameof(Repuestos.Descripcion), "La descripción es obligatoria.")]
    [InlineData(nameof(Repuestos.Marca), "La marca es obligatoria.")]
    [InlineData(nameof(Repuestos.Categoria), "La categoría es obligatoria.")]
    public void Validar_CampoObligatorioVacio_DaError(string campo, string mensaje)
    {
        foreach (var vacio in new[] { "", "   " })
        {
            var repuesto = Datos.Repuesto();
            typeof(Repuestos).GetProperty(campo)!.SetValue(repuesto, vacio);

            Assert.Contains(mensaje, Validacion.ErroresDe(repuesto, campo));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Validar_PrecioCeroONegativo_DaError(int precio)
    {
        var repuesto = Datos.Repuesto();
        repuesto.PrecioVenta = precio;

        Assert.Contains("El precio de venta debe ser mayor que cero.", Validacion.ErroresDe(repuesto, nameof(Repuestos.PrecioVenta)));
    }

    [Fact]
    public void Validar_ExistenciaNegativa_DaError()
    {
        var repuesto = Datos.Repuesto(existencia: -1);

        Assert.Contains("La existencia no puede ser negativa.", Validacion.ErroresDe(repuesto, nameof(Repuestos.Existencia)));
    }
}
