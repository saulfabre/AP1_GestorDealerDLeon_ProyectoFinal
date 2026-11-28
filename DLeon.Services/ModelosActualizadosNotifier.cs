namespace DLeon.Services;

public sealed class ModelosActualizadosNotifier
{
    public event Action? Changed;

    public void NotifyChanged() => Changed?.Invoke();
}
