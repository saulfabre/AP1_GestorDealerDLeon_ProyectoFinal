using System.ComponentModel.DataAnnotations;

namespace DLeon.Data.Models;

public class Proveedores
{
    [Key]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El RNC es obligatorio.")]
    public string RNC { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    public string Telefono { get; set; } = "";

    // Opcional: vacío es válido; si se escribe, debe tener formato de correo.
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "El correo no es válido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    public string Direccion { get; set; } = "";
    
    public bool Activo { get; set; } = true;

    public List<Repuestos> Repuestos { get; set; } = new();
}
