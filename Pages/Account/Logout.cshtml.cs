using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DLeon.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AP1_GestorDealer_ProyectoFinal.Pages.Account;

/// <summary>
/// Cierra la sesión solo por POST con token antiforgery (formulario del layout),
/// así un enlace o imagen de otro sitio no puede cerrarle la sesión al usuario.
/// Es AllowAnonymous para que el cierre por inactividad funcione aunque la cookie ya haya vencido.
/// </summary>
[AllowAnonymous]
public class LogoutModel(SignInManager<UsuarioAplicacion> signInManager) : PageModel
{
    public async Task<IActionResult> OnPostAsync(string? motivo)
    {
        await signInManager.SignOutAsync();
        var razon = motivo == "inactividad" ? "inactividad" : "salida";
        return LocalRedirect($"/Account/Login?motivo={razon}");
    }

    // Abrir /Account/Logout escribiendo la dirección ya no cierra la sesión: vuelve al inicio.
    public IActionResult OnGet() => LocalRedirect("/");
}
