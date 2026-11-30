using AP1_GestorDealer_ProyectoFinal;
using AP1_GestorDealer_ProyectoFinal.Components;
using AP1_GestorDealer_ProyectoFinal.Identity;
using Microsoft.AspNetCore.Authorization;
using DLeon.Data.Context;
using DLeon.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;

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
builder.Services.AddScoped<DashboardServices>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<PermisosServices>();
builder.Services.AddSingleton<IAuthorizationHandler, ModuloAuthorizationHandler>();
builder.Services.AddHostedService<DatabaseMigrationHostedService>();

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConStr")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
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
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization();

app.Run();
