using Microsoft.AspNetCore.Identity;
using DLeon.Data.Models;

namespace AP1_GestorDealer_ProyectoFinal.Identity;

public static class IdentityInicializador
{
    public static async Task InicializarAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        using var scope = servicios.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioAplicacion>>();

        if (!await roles.RoleExistsAsync(RolesSistema.Administrador))
            await roles.CreateAsync(new IdentityRole(RolesSistema.Administrador));

        if (!await roles.RoleExistsAsync(RolesSistema.Empleado))
            await roles.CreateAsync(new IdentityRole(RolesSistema.Empleado));

        var correo = configuracion["Identity:AdminEmail"];
        var contrasena = configuracion["Identity:AdminPassword"];
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            return;

        var administrador = await usuarios.FindByEmailAsync(correo);
        if (administrador == null)
        {
            administrador = new UsuarioAplicacion { UserName = correo, Email = correo, EmailConfirmed = true };
            var resultado = await usuarios.CreateAsync(administrador, contrasena);
            if (!resultado.Succeeded)
                return;
        }

        if (!await usuarios.IsInRoleAsync(administrador, RolesSistema.Administrador))
            await usuarios.AddToRoleAsync(administrador, RolesSistema.Administrador);
    }
}
