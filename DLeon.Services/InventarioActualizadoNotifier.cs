namespace DLeon.Services;

/// <summary>
/// Avisa a todas las pantallas abiertas que la cantidad de algún vehículo cambió
/// (al guardar un vehículo o al registrar, editar o eliminar una compra de vehículos),
/// para que Modelos, Vehículos, Compras y el detalle muestren el mismo valor.
/// </summary>
public sealed class InventarioActualizadoNotifier
{
    public event Action? Changed;

    public void NotifyChanged() => Changed?.Invoke();
}
