using DLeon.Data.Context;
using DLeon.Data.Models;

namespace DLeon.Tests.Infraestructura;

/// <summary>
/// Crea entidades válidas para las pruebas (patrón "Object Mother").
/// Cada prueba cambia solo el dato que le interesa, así se lee claro qué se está probando.
/// </summary>
public static class Datos
{
    private static int consecutivo;
    private static int Siguiente() => Interlocked.Increment(ref consecutivo);

    public static Clientes Cliente(string nombre = "Juan Pérez") => new()
    {
        Nombre = nombre,
        Cedula = $"001-{Siguiente():D7}-1",
        Telefono = "809-555-0101",
        Correo = "juan@correo.com",
        Direccion = "Calle Duarte #10, Santiago",
        Activo = true
    };

    public static Proveedores Proveedor(string nombre = "Repuestos del Cibao") => new()
    {
        Nombre = nombre,
        RNC = $"1-{Siguiente():D8}",
        Telefono = "809-555-0202",
        Correo = "ventas@cibao.com",
        Direccion = "Av. Estrella Sadhalá, Santiago",
        Activo = true
    };

    public static Repuestos Repuesto(string nombre = "Filtro de aceite", int existencia = 10) => new()
    {
        Nombre = nombre,
        Descripcion = "Filtro para motor 1.8L",
        Marca = "Bosch",
        Categoria = "Filtros",
        PrecioVenta = 850m,
        Existencia = existencia,
        Activo = true
    };

    public static Modelos Modelo(string marca = "Toyota", string nombre = "Corolla") => new()
    {
        Marca = marca,
        Nombre = nombre,
        Activo = true
    };

    public static Vehiculos Vehiculo(int modeloId, int cantidad = 1, string estado = "Disponible") => new()
    {
        ModeloId = modeloId,
        Ano = 2022,
        Matricula = $"A{Siguiente():D6}",
        Color = "Blanco",
        Precio = 1_250_000m,
        Kilometraje = 15_000,
        Cantidad = cantidad,
        Tipo = "Sedán",
        Combustible = "Gasolina",
        Transmision = "Automática",
        Estado = estado
    };

    // ---------- Registro directo en la base (para preparar escenarios) ----------

    public static async Task<T> Guardar<T>(BaseDatosPrueba db, T entidad) where T : class
    {
        await using var contexto = db.CreateDbContext();
        contexto.Add(entidad);
        await contexto.SaveChangesAsync();
        return entidad;
    }

    /// <summary>Crea un modelo y un vehículo disponible listo para vender.</summary>
    public static async Task<Vehiculos> VehiculoEnInventario(BaseDatosPrueba db, int cantidad = 1)
    {
        var modelo = await Guardar(db, Modelo(nombre: $"Corolla {Siguiente()}"));
        return await Guardar(db, Vehiculo(modelo.ModeloId, cantidad));
    }

    /// <summary>Crea una venta de vehículo mínima (cliente + vehículo vendido) directo en la base.</summary>
    public static async Task<VentasVehiculos> VentaVehiculoRegistrada(BaseDatosPrueba db)
    {
        var cliente = await Guardar(db, Cliente());
        var vehiculo = await VehiculoEnInventario(db);
        return await Guardar(db, new VentasVehiculos
        {
            ClienteId = cliente.ClienteId,
            Fecha = DateTime.Today,
            NumeroFactura = $"A-{Siguiente():D5}",
            Total = vehiculo.Precio,
            Detalles = { new VentasVehiculosDetalles { VehiculoId = vehiculo.VehiculoId, Cantidad = 1, Precio = vehiculo.Precio } }
        });
    }

    public static async Task<T?> Leer<T>(BaseDatosPrueba db, params object[] llave) where T : class
    {
        await using Contexto contexto = db.CreateDbContext();
        return await contexto.FindAsync<T>(llave);
    }
}
