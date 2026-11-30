using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DLeon.Data.Models;

public class Seguros : IValidatableObject
{
    [Key]
    public int SeguroId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una venta.")]
    public int VentaId { get; set; }

    [Required(ErrorMessage = "La aseguradora es obligatoria.")]
    public string Aseguradora { get; set; } = "";

    [Required(ErrorMessage = "El número de póliza es obligatorio.")]
    public string NumeroPoliza { get; set; } = "";

    [Required(ErrorMessage = "Seleccione el tipo de cobertura.")]
    public string TipoCobertura { get; set; } = "Estandar";

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(1));

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ErrorMessage = "El monto debe ser mayor que cero.")]
    public decimal Monto { get; set; }

    public string Observacion { get; set; } = "";

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = "Vigente";

    [ForeignKey(nameof(VentaId))]
    public VentasVehiculos? Venta { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaFin < FechaInicio)
        {
            yield return new ValidationResult("El vencimiento debe ser posterior al inicio.", new[] { nameof(FechaFin) });
        }
    }
}
