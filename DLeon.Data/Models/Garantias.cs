using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DLeon.Data.Models;

public class Garantias : IValidatableObject
{
    [Key]
    public int GarantiaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una venta.")]
    public int VentaVehiculoId { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = "Vigente";

    [ForeignKey(nameof(VentaVehiculoId))]
    public VentasVehiculos? Venta { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaFin < FechaInicio)
        {
            yield return new ValidationResult("La fecha de fin debe ser posterior al inicio.", new[] { nameof(FechaFin) });
        }
    }
}
