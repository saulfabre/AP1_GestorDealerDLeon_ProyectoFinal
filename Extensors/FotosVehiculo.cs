using System.Text.Json;

namespace RegistroEstudiantesBlazor.Extensors;

/// <summary>
/// El campo Vehiculos.Foto guarda una lista JSON de rutas (["/uploads/vehiculos/a.webp", ...]).
/// Los vehículos antiguos guardaban una sola ruta como texto. Estas funciones aceptan ambos formatos.
/// </summary>
public static class FotosVehiculo
{
    public static List<string> Obtener(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return new();

        try
        {
            var fotos = JsonSerializer.Deserialize<List<string>>(valor);
            if (fotos is not null)
                return fotos.Where(f => !string.IsNullOrWhiteSpace(f)).ToList();
        }
        catch (JsonException)
        {
            // Formato antiguo: una sola ruta.
        }

        return new() { valor };
    }

    /// <summary>La primera foto, o "" si el vehículo no tiene fotos.</summary>
    public static string Principal(string? valor) => Obtener(valor).FirstOrDefault() ?? "";
}
