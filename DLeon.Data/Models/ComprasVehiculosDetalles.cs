using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class ComprasVehiculosDetalles
{
    [Key]
    public int DetalleId { get; set; }

    public int CompraVehiculoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo.")]
    public int VehiculoId { get; set; }

    public Vehiculos? Vehiculo { get; set; }

    [Range(1, 100000, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El costo debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    public ComprasVehiculos? Compra { get; set; }
}
