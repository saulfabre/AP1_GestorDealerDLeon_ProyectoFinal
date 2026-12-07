namespace DLeon.Services;

public sealed class PerfilImagenActualizador
{
    public event Action<string?>? ImagenCambiada;

    public void NotificarCambio(string? imagen) => ImagenCambiada?.Invoke(imagen);
}
