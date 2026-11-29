using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class ComprasRepuestos
{
    [Key]
    public int CompraId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    public int ProveedorId { get; set; }

    public Proveedores? Proveedor { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    public string NumeroFactura { get; set; } = "";

    public string Observacion { get; set; } = "";

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "El total no puede ser negativo.")]
    public decimal Total { get; set; }

    public List<ComprasRepuestosDetalles> Detalles { get; set; } = new();
}
