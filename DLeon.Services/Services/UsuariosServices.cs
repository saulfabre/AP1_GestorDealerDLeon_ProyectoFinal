using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services;

public class UsuariosServices(UserManager<IdentityUser> usuarios)
{
    public async Task<List<UsuarioAdministrar>> GetList()
    {
        var lista = new List<UsuarioAdministrar>();
        foreach (var usuario in await usuarios.Users.ToListAsync())
        {
            var roles = await usuarios.GetRolesAsync(usuario);
            var activo = usuario.LockoutEnd == null || usuario.LockoutEnd <= DateTimeOffset.UtcNow;
            lista.Add(new UsuarioAdministrar(usuario, string.Join(", ", roles), activo));
        }

        return lista;
    }

    public async Task<UsuarioAdministrar?> Buscar(string usuarioId)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId);
        if (usuario == null)
            return null;

        var roles = await usuarios.GetRolesAsync(usuario);
        var activo = usuario.LockoutEnd == null || usuario.LockoutEnd <= DateTimeOffset.UtcNow;
        return new UsuarioAdministrar(usuario, string.Join(", ", roles), activo);
    }

    public async Task<IdentityResult> Crear(string correo, string contrasena, string rol)
    {
        if (!RolValido(rol))
            return Error("Seleccione un rol válido.");

        var usuario = new IdentityUser { UserName = correo, Email = correo, EmailConfirmed = true };
        var resultado = await usuarios.CreateAsync(usuario, contrasena);
        if (!resultado.Succeeded)
            return resultado;

        resultado = await usuarios.AddToRoleAsync(usuario, rol);
        if (!resultado.Succeeded)
            await usuarios.DeleteAsync(usuario);

        return resultado;
    }

    public async Task<IdentityResult> CambiarRol(string usuarioId, string rol)
{
    if (!RolValido(rol))
        return Error("Seleccione un rol válido.");

    var usuario = await usuarios.FindByIdAsync(usuarioId);
    if (usuario == null)
        return Error("No se encontró el usuario.");

    var rolesAnteriores = await usuarios.GetRolesAsync(usuario);

    await usuarios.RemoveFromRolesAsync(usuario, rolesAnteriores);
    var resultado = await usuarios.AddToRoleAsync(usuario, rol);
    if (resultado.Succeeded)
        await usuarios.UpdateSecurityStampAsync(usuario); // cierra su sesión para que entre con el rol nuevo
    return resultado;
}

    public async Task<IdentityResult> CambiarEstado(string usuarioId, bool activo)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId);
        if (usuario == null)
            return Error("No se encontró el usuario.");

        usuario.LockoutEnabled = true;
        usuario.LockoutEnd = activo ? null : DateTimeOffset.MaxValue;
        await usuarios.UpdateSecurityStampAsync(usuario);
        return await usuarios.UpdateAsync(usuario);
    }

    public async Task<IdentityResult> RestablecerContrasena(string usuarioId, string contrasena)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId);
        if (usuario == null)
            return Error("No se encontró el usuario.");

        var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
        return await usuarios.ResetPasswordAsync(usuario, token, contrasena);
    }

    private static bool RolValido(string rol)
    {
        return rol == "Administrador" || rol == "Empleado";
    }

    private static IdentityResult Error(string mensaje)
    {
        return IdentityResult.Failed(new IdentityError { Description = mensaje });
    }
}

public record UsuarioAdministrar(IdentityUser Cuenta, string Rol, bool Activo);
