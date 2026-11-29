using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class ComprasVehiculos
{
    [Key]
    public int CompraVehiculoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    public int ProveedorId { get; set; }

    public Proveedores? Proveedor { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    public string NumeroFactura { get; set; } = "";

    public string Observacion { get; set; } = "";

    public decimal Total { get; set; }

    public List<ComprasVehiculosDetalles> Detalles { get; set; } = new();
}
