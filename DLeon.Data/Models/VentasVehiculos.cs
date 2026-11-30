using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class VentasVehiculos
{
    [Key]
    public int VentaVehiculoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    public Clientes? Cliente { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    [StringLength(50, ErrorMessage = "El número de factura no puede superar 50 caracteres.")]
    public string NumeroFactura { get; set; } = "";

    [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string ArchivoFactura { get; set; } = "";

    public string Observacion { get; set; } = "";

    public decimal Total { get; set; }

    public List<VentasVehiculosDetalles> Detalles { get; set; } = new();
}
