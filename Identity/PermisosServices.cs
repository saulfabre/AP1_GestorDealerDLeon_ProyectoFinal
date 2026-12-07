using System.Security.Claims;
using DLeon.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AP1_GestorDealer_ProyectoFinal.Identity;

/// <summary>
/// Guarda los módulos permitidos de cada rol como claims del rol (tabla AspNetRoleClaims),
/// así no hace falta una migración nueva. El Administrador siempre tiene acceso a todo.
/// </summary>
public class PermisosServices(IDbContextFactory<Contexto> contextFactory, IMemoryCache cache)
{
    private const string MarcaInicializado = "PermisosInicializados";
    private static string ClaveCache(string rol) => $"permisos-rol-{rol}";

    public static readonly string[] RolesPermitidos = [RolesSistema.Administrador, RolesSistema.Empleado];

    public async Task<HashSet<string>> ObtenerModulos(string rol)
    {
        if (rol == RolesSistema.Administrador)
            return ModulosSistema.Todos.Select(m => m.Clave).ToHashSet();

        if (cache.TryGetValue(ClaveCache(rol), out HashSet<string>? modulos) && modulos is not null)
            return modulos;

        await using var contexto = await contextFactory.CreateDbContextAsync();
        var rolId = await contexto.Roles.Where(r => r.Name == rol).Select(r => r.Id).FirstOrDefaultAsync();
        modulos = rolId is null
            ? new HashSet<string>()
            : (await contexto.RoleClaims
                .Where(c => c.RoleId == rolId && c.ClaimType == ModulosSistema.TipoClaim)
                .Select(c => c.ClaimValue!)
                .ToListAsync()).ToHashSet();

        cache.Set(ClaveCache(rol), modulos, TimeSpan.FromMinutes(10));
        return modulos;
    }

    public async Task<bool> TieneAcceso(ClaimsPrincipal usuario, string modulo)
    {
        if (usuario.Identity?.IsAuthenticated != true)
            return false;
        if (usuario.IsInRole(RolesSistema.Administrador))
            return true;

        foreach (var rol in RolesPermitidos.Where(usuario.IsInRole))
        {
            if ((await ObtenerModulos(rol)).Contains(modulo))
                return true;
        }

        return false;
    }

    public async Task<bool> Guardar(string rol, IEnumerable<string> modulos)
    {
        if (rol != RolesSistema.Empleado)
            return false;

        var validos = ModulosSistema.Todos.Select(m => m.Clave).ToHashSet();
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var rolId = await contexto.Roles.Where(r => r.Name == rol).Select(r => r.Id).FirstOrDefaultAsync();
        if (rolId is null)
            return false;

        var actuales = await contexto.RoleClaims
            .Where(c => c.RoleId == rolId && c.ClaimType == ModulosSistema.TipoClaim)
            .ToListAsync();
        contexto.RoleClaims.RemoveRange(actuales);
        contexto.RoleClaims.AddRange(modulos.Where(validos.Contains).Distinct().Select(m =>
            new IdentityRoleClaim<string> { RoleId = rolId, ClaimType = ModulosSistema.TipoClaim, ClaimValue = m }));
        await contexto.SaveChangesAsync();

        cache.Remove(ClaveCache(rol));
        return true;
    }

    /// <summary>
    /// La primera vez que corre el sistema le da al Empleado todos los módulos excepto el Dashboard,
    /// para que nadie pierda acceso al actualizar. Después el administrador decide.
    /// </summary>
    public async Task InicializarEmpleado()
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var rolId = await contexto.Roles.Where(r => r.Name == RolesSistema.Empleado).Select(r => r.Id).FirstOrDefaultAsync();
        if (rolId is null)
            return;

        var claimsCambiados = false;
        // El chat es nuevo y debe estar disponible también para empleados de bases ya inicializadas.
        if (!await contexto.RoleClaims.AnyAsync(c => c.RoleId == rolId && c.ClaimType == ModulosSistema.TipoClaim && c.ClaimValue == ModulosSistema.Mensajes))
        {
            contexto.RoleClaims.Add(new IdentityRoleClaim<string> { RoleId = rolId, ClaimType = ModulosSistema.TipoClaim, ClaimValue = ModulosSistema.Mensajes });
            claimsCambiados = true;
        }

        if (await contexto.RoleClaims.AnyAsync(c => c.RoleId == rolId && c.ClaimType == MarcaInicializado))
        {
            if (claimsCambiados) await contexto.SaveChangesAsync();
            if (claimsCambiados) cache.Remove(ClaveCache(RolesSistema.Empleado));
            return;
        }

        contexto.RoleClaims.Add(new IdentityRoleClaim<string> { RoleId = rolId, ClaimType = MarcaInicializado, ClaimValue = "1" });
        if (!await contexto.RoleClaims.AnyAsync(c => c.RoleId == rolId && c.ClaimType == ModulosSistema.TipoClaim && c.ClaimValue != ModulosSistema.Mensajes))
        {
            contexto.RoleClaims.AddRange(ModulosSistema.Todos
                .Where(m => m.Clave != ModulosSistema.Dashboard && m.Clave != ModulosSistema.Mensajes)
                .Select(m => new IdentityRoleClaim<string> { RoleId = rolId, ClaimType = ModulosSistema.TipoClaim, ClaimValue = m.Clave }));
        }

        await contexto.SaveChangesAsync();
        if (claimsCambiados) cache.Remove(ClaveCache(RolesSistema.Empleado));
    }
}

public record ModuloRequirement(string Modulo) : IAuthorizationRequirement;

public class ModuloAuthorizationHandler(PermisosServices permisos) : AuthorizationHandler<ModuloRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ModuloRequirement requirement)
    {
        if (await permisos.TieneAcceso(context.User, requirement.Modulo))
            context.Succeed(requirement);
    }
}
