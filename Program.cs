using AP1_GestorDealer_ProyectoFinal;
using AP1_GestorDealer_ProyectoFinal.Components;
using DLeon.Data.Context;
using DLeon.Services;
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
builder.Services.AddHostedService<DatabaseMigrationHostedService>();

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConStr")));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseDealerRequestPipeline();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
