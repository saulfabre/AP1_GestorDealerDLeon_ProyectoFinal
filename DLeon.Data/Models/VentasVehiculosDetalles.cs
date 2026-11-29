using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class VentasVehiculosDetalles
{
    [Key]
    public int DetalleId { get; set; }

    public int VentaVehiculoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo.")]
    public int VehiculoId { get; set; }

    public Vehiculos? Vehiculo { get; set; }

    [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    public VentasVehiculos? Venta { get; set; }
}
