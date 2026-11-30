using BlazorBootstrap;
using Aplicada1.Core;

namespace RegistroEstudiantesBlazor.Extensors;

public static class ToastServiceExtensions
{
    public static ToastMessage ShowToast(this ToastService toastService, ToastType toastType, string title, string? customMessage = null) {
        var message = new ToastMessage() {
            Type = toastType,
            Title = title,
            Message = customMessage ?? "Operación completada."
        };
        toastService.Notify(message);
        return message;
    }

    public static ToastMessage ShowSuccess(this ToastService toastService, string? customMessage = null,
        string title = "Correcto") {
        return toastService.ShowToast(ToastType.Success, title, customMessage);
    }

    public static ToastMessage ShowWarning(this ToastService toastService, string? customMessage = null,
        string title = "Aviso") {
        return toastService.ShowToast(ToastType.Warning, title, customMessage);
    }

    public static ToastMessage ShowError(this ToastService toastService, string? customMessage = null,
        string title = "Error") {
        return toastService.ShowToast(ToastType.Danger, title, customMessage);
    }

    /// <summary>
    /// Ejecuta un guardado o eliminación y muestra el aviso correspondiente:
    /// verde con <paramref name="exito"/> si salió bien, o rojo con el motivo si falló.
    /// Devuelve true solo si la operación se completó.
    /// </summary>
    public static async Task<bool> EjecutarAsync(this ToastService toastService, Func<Task<Result>> accion,
        string exito, string error)
    {
        try
        {
            var resultado = await accion();

            // Los servicios devuelven Result.Success(false) cuando no se guardó o no se eliminó nada.
            if (resultado.IsSuccess && resultado is not Result<bool> { Value: false })
            {
                toastService.ShowSuccess(exito);
                return true;
            }

            var detalle = resultado.IsSuccess ? null : resultado.Error.Description;
            toastService.ShowError(string.IsNullOrWhiteSpace(detalle) ? error : detalle);
            return false;
        }
        catch (Exception ex)
        {
            toastService.ShowError(MensajeDeExcepcion(ex, error));
            return false;
        }
    }

    private static string MensajeDeExcepcion(Exception ex, string porDefecto)
    {
        for (var actual = ex; actual is not null; actual = actual.InnerException)
        {
            if (actual is Microsoft.Data.SqlClient.SqlException sql)
            {
                return sql.Number switch
                {
                    547 => $"{porDefecto} El registro está relacionado con otros datos (ventas, compras, garantías u otros).",
                    2601 or 2627 => $"{porDefecto} Ya existe un registro con esos datos.",
                    _ => $"{porDefecto} Verifique la conexión con la base de datos."
                };
            }
        }

        return porDefecto;
    }
}
