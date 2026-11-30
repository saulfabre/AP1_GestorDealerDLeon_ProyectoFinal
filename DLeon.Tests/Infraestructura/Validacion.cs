using System.ComponentModel.DataAnnotations;

namespace DLeon.Tests.Infraestructura;

/// <summary>
/// Valida un modelo con sus DataAnnotations, igual que hace el DataAnnotationsValidator de los formularios.
/// </summary>
public static class Validacion
{
    public static List<ValidationResult> Errores(object modelo)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(modelo, new ValidationContext(modelo), resultados, validateAllProperties: true);
        return resultados;
    }

    /// <summary>Mensajes de error asociados a una propiedad concreta.</summary>
    public static List<string> ErroresDe(object modelo, string propiedad) =>
        Errores(modelo)
            .Where(r => r.MemberNames.Contains(propiedad))
            .Select(r => r.ErrorMessage ?? "")
            .ToList();

    public static void AssertValido(object modelo)
    {
        var errores = Errores(modelo);
        Assert.True(errores.Count == 0,
            "Se esperaba un modelo válido, pero tiene errores: " + string.Join(" | ", errores.Select(e => e.ErrorMessage)));
    }
}
