using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class VentasRepuestosDetalles
{
    [Key]
    public int DetalleId { get; set; }

    public int VentaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un repuesto.")]
    public int RepuestoId { get; set; }

    public Repuestos? Repuesto { get; set; }

    [Range(1, 1000000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    public VentasRepuestos? Venta { get; set; }
}
