using AP1_GestorDealer_ProyectoFinal;
using AP1_GestorDealer_ProyectoFinal.Components;
using DLeon.Data.Context;
using DLeon.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorPages();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseDealerRequestPipeline();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization();

app.Run();
