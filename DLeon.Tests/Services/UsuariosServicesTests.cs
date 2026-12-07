using DLeon.Data.Context;
using DLeon.Data.Models;
using DLeon.Services;
using DLeon.Tests.Infraestructura;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace DLeon.Tests.Services;

public sealed class UsuariosServicesTests : IDisposable
{
    private const string Clave = "Clave#2026";

    private readonly BaseDatosPrueba db = new();
    private readonly ServiceProvider proveedor;
    private readonly IServiceScope alcance;
    private readonly UserManager<UsuarioAplicacion> usuarios;
    private readonly UsuariosServices servicio;

    public UsuariosServicesTests()
    {
        // Identity real (UserManager + tablas de Identity) sobre la base de prueba,
        // con las mismas reglas de contraseña por defecto que usa la app.
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AddScoped<Contexto>(_ => db.CreateDbContext());
        servicios.AddIdentityCore<UsuarioAplicacion>(o => o.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<Contexto>()
            .AddTokenProvider<TokenDePrueba>(TokenOptions.DefaultProvider);

        proveedor = servicios.BuildServiceProvider();
        alcance = proveedor.CreateScope();
        usuarios = alcance.ServiceProvider.GetRequiredService<UserManager<UsuarioAplicacion>>();
        servicio = new UsuariosServices(usuarios);

        var roles = alcance.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        roles.CreateAsync(new IdentityRole("Administrador")).GetAwaiter().GetResult();
        roles.CreateAsync(new IdentityRole("Empleado")).GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        alcance.Dispose();
        proveedor.Dispose();
        db.Dispose();
    }

    private async Task<string> CrearUsuario(string correo = "empleado@dleon.com", string rol = "Empleado")
    {
        var resultado = await servicio.Crear(correo, Clave, rol);
        Assert.True(resultado.Succeeded, string.Join(" ", resultado.Errors.Select(e => e.Description)));
        return (await usuarios.FindByEmailAsync(correo))!.Id;
    }

    // ---------- Crear ----------

    [Theory]
    [InlineData("Empleado")]
    [InlineData("Administrador")]
    public async Task Crear_ConRolValido_CreaLaCuentaConEseRol(string rol)
    {
        var id = await CrearUsuario("nuevo@dleon.com", rol);

        var usuario = (await servicio.Buscar(id))!;
        Assert.Equal("nuevo@dleon.com", usuario.Cuenta.Email);
        Assert.Equal(rol, usuario.Rol);
        Assert.True(usuario.Activo);
        Assert.True(await usuarios.CheckPasswordAsync(usuario.Cuenta, Clave));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Gerente")]
    [InlineData("administrador")]
    public async Task Crear_RolNoPermitido_NoCreaLaCuenta(string rol)
    {
        var resultado = await servicio.Crear("x@dleon.com", Clave, rol);

        Assert.False(resultado.Succeeded);
        Assert.Contains(resultado.Errors, e => e.Description.Contains("rol"));
        Assert.Null(await usuarios.FindByEmailAsync("x@dleon.com"));
    }

    [Fact]
    public async Task Crear_CorreoRepetido_Falla()
    {
        await CrearUsuario("repetido@dleon.com");

        var resultado = await servicio.Crear("repetido@dleon.com", Clave, "Empleado");

        Assert.False(resultado.Succeeded);
        Assert.Single(await servicio.GetList());
    }

    [Theory]
    [InlineData("corta1!")]       // menos de 6 caracteres... y sin mayúscula
    [InlineData("sinnumero!A")]   // sin número
    [InlineData("SinSimbolo1")]   // sin símbolo
    [InlineData("")]              // vacía
    public async Task Crear_ContrasenaDebil_NoCreaLaCuenta(string clave)
    {
        var resultado = await servicio.Crear("debil@dleon.com", clave, "Empleado");

        Assert.False(resultado.Succeeded);
        Assert.Null(await usuarios.FindByEmailAsync("debil@dleon.com"));
    }

    // ---------- Leer ----------

    [Fact]
    public async Task GetList_DevuelveTodosConSuRol()
    {
        await CrearUsuario("a@dleon.com", "Administrador");
        await CrearUsuario("b@dleon.com", "Empleado");

        var lista = await servicio.GetList();

        Assert.Equal(2, lista.Count);
        Assert.Contains(lista, u => u.Cuenta.Email == "a@dleon.com" && u.Rol == "Administrador");
        Assert.Contains(lista, u => u.Cuenta.Email == "b@dleon.com" && u.Rol == "Empleado");
    }

    [Fact]
    public async Task Buscar_IdInexistente_DevuelveNull()
    {
        Assert.Null(await servicio.Buscar(Guid.NewGuid().ToString()));
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task CambiarRol_DeEmpleadoAAdministrador_QuedaSoloConElNuevoRol()
    {
        var id = await CrearUsuario();

        var resultado = await servicio.CambiarRol(id, "Administrador");

        Assert.True(resultado.Succeeded);
        var roles = await usuarios.GetRolesAsync((await usuarios.FindByIdAsync(id))!);
        Assert.Equal(new[] { "Administrador" }, roles);
    }

    [Fact]
    public async Task CambiarRol_CambiaElSelloDeSeguridad_ParaCerrarLaSesion()
    {
        var id = await CrearUsuario();
        var selloAntes = (await usuarios.FindByIdAsync(id))!.SecurityStamp;

        await servicio.CambiarRol(id, "Administrador");

        Assert.NotEqual(selloAntes, (await usuarios.FindByIdAsync(id))!.SecurityStamp);
    }

    [Fact]
    public async Task CambiarRol_RolInvalido_NoCambia()
    {
        var id = await CrearUsuario();

        var resultado = await servicio.CambiarRol(id, "SuperUsuario");

        Assert.False(resultado.Succeeded);
        Assert.Equal("Empleado", (await servicio.Buscar(id))!.Rol);
    }

    [Fact]
    public async Task CambiarRol_UsuarioInexistente_Falla()
    {
        var resultado = await servicio.CambiarRol("no-existe", "Empleado");

        Assert.False(resultado.Succeeded);
        Assert.Contains(resultado.Errors, e => e.Description == "No se encontró el usuario.");
    }

    [Fact]
    public async Task CambiarEstado_DesactivarYActivar()
    {
        var id = await CrearUsuario();

        Assert.True((await servicio.CambiarEstado(id, activo: false)).Succeeded);
        var desactivado = (await servicio.Buscar(id))!;
        Assert.False(desactivado.Activo);
        Assert.True(await usuarios.IsLockedOutAsync(desactivado.Cuenta));

        Assert.True((await servicio.CambiarEstado(id, activo: true)).Succeeded);
        Assert.True((await servicio.Buscar(id))!.Activo);
    }

    [Fact]
    public async Task CambiarEstado_UsuarioInexistente_Falla()
    {
        Assert.False((await servicio.CambiarEstado("no-existe", false)).Succeeded);
    }

    [Fact]
    public async Task RestablecerContrasena_NuevaValida_PermiteEntrarConElla()
    {
        var id = await CrearUsuario();

        var resultado = await servicio.RestablecerContrasena(id, "Nueva#Clave1");

        Assert.True(resultado.Succeeded);
        var cuenta = (await usuarios.FindByIdAsync(id))!;
        Assert.True(await usuarios.CheckPasswordAsync(cuenta, "Nueva#Clave1"));
        Assert.False(await usuarios.CheckPasswordAsync(cuenta, Clave));
    }

    [Fact]
    public async Task RestablecerContrasena_Debil_NoCambiaLaClave()
    {
        var id = await CrearUsuario();

        Assert.False((await servicio.RestablecerContrasena(id, "123")).Succeeded);
        Assert.True(await usuarios.CheckPasswordAsync((await usuarios.FindByIdAsync(id))!, Clave));
    }

    [Fact]
    public async Task RestablecerContrasena_UsuarioInexistente_Falla()
    {
        Assert.False((await servicio.RestablecerContrasena("no-existe", "Nueva#Clave1")).Succeeded);
    }

    /// <summary>
    /// Proveedor de tokens mínimo para pruebas (el de la app necesita DataProtection de ASP.NET).
    /// Genera un token ligado al sello de seguridad del usuario, que es lo que importa aquí.
    /// </summary>
    private sealed class TokenDePrueba : IUserTwoFactorTokenProvider<UsuarioAplicacion>
    {
        public Task<string> GenerateAsync(string purpose, UserManager<UsuarioAplicacion> manager, UsuarioAplicacion user) =>
            Task.FromResult($"{purpose}:{user.Id}:{user.SecurityStamp}");

        public Task<bool> ValidateAsync(string purpose, string token, UserManager<UsuarioAplicacion> manager, UsuarioAplicacion user) =>
            Task.FromResult(token == $"{purpose}:{user.Id}:{user.SecurityStamp}");

        public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<UsuarioAplicacion> manager, UsuarioAplicacion user) =>
            Task.FromResult(false);
    }
}
