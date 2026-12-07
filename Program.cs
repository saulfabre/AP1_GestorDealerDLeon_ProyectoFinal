using AP1_GestorDealer_ProyectoFinal;
using AP1_GestorDealer_ProyectoFinal.Components;
using AP1_GestorDealer_ProyectoFinal.Identity;
using Microsoft.AspNetCore.Authorization;
using DLeon.Data.Context;
using DLeon.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;
using DLeon.Data.Models;
using DLeon.Services.Chat;
using SignalR.Messages;
using SignalR.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBlazorBootstrap();
builder.Services.AddScoped<VehiculosServices>();
builder.Services.AddScoped<ModelosServices>();
builder.Services.AddSingleton<ModelosActualizadosNotifier>();
builder.Services.AddSingleton<InventarioActualizadoNotifier>();
builder.Services.AddScoped<ProveedoresServices>();
builder.Services.AddScoped<ClientesServices>();
builder.Services.AddScoped<RepuestosServices>();
builder.Services.AddScoped<ComprasRepuestosServices>();
builder.Services.AddScoped<VentasRepuestosServices>();
builder.Services.AddScoped<VentasVehiculosServices>();
builder.Services.AddScoped<GarantiasServices>();
builder.Services.AddScoped<SegurosServices>();
builder.Services.AddScoped<UsuariosServices>();
builder.Services.AddScoped<PerfilImagenActualizador>();
builder.Services.AddScoped<DashboardServices>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddSingleton<PresenceTracker>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<PermisosServices>();
builder.Services.AddSingleton<IAuthorizationHandler, ModuloAuthorizationHandler>();
builder.Services.AddHostedService<DatabaseMigrationHostedService>();

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConStr")));

builder.Services.AddIdentity<UsuarioAplicacion, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<Contexto>()
    .AddErrorDescriber<IdentityErroresEspanol>()
    .AddDefaultTokenProviders();

// Revisa cada minuto si al usuario le cambiaron el rol o lo desactivaron.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/AccesoDenegado";
    // Respaldo del servidor para la inactividad. El navegador cierra la sesión a los 30 minutos
    // (wwwroot/js/sesion-inactividad.js); la cookie dura un poco más y se renueva mientras hay actividad,
    // así nunca vence antes que el contador del navegador, pero tampoco queda abierta indefinidamente.
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
    foreach (var modulo in ModulosSistema.Todos)
        options.AddPolicy(ModulosSistema.Politica + modulo.Clave, policy =>
            policy.RequireAuthenticatedUser().AddRequirements(new ModuloRequirement(modulo.Clave)));
});
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorPages();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseDealerRequestPipeline();
// Los archivos estáticos van antes del enrutamiento. Si no, el comodín {**path:file} que agrega
// MapStaticAssets atrapa las fotos subidas (wwwroot/uploads, excluidas del build en el .csproj)
// y nunca llegan a UseStaticFiles: con sesión dan 404 y sin sesión mandan al login.
var tiposContenido = new FileExtensionContentTypeProvider();
tiposContenido.Mappings[".avif"] = "image/avif";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = tiposContenido });
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages();
app.MapHub<MessagesHub>(MensajesSignalR.Ruta).RequireAuthorization();
// El navegador lo llama mientras hay actividad para renovar la cookie de sesión.
app.MapGet("/Account/MantenerSesion", () => Results.NoContent()).RequireAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization()
    // blazor.web.js pide esta lista de scripts también en el login (sin sesión). Si exige sesión,
    // recibe el HTML del login en vez de JSON y llena la consola de errores. No expone datos.
    .Add(endpoint =>
    {
        if (endpoint is RouteEndpointBuilder ruta && ruta.RoutePattern.RawText?.Contains("_blazor/initializers") == true)
            endpoint.Metadata.Add(new AllowAnonymousAttribute());
    });

app.Run();
