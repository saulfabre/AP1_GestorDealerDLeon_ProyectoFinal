using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class VentasRepuestos
{
    [Key]
    public int VentaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    public Clientes? Cliente { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    public string NumeroFactura { get; set; } = "";

    public string Observacion { get; set; } = "";

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "El total no puede ser negativo.")]
    public decimal Total { get; set; }

    public List<VentasRepuestosDetalles> Detalles { get; set; } = new();
}
