using DLeon.Data.Context;
using DLeon.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConStr")));

builder.Services.AddSingleton<ModelosActualizadosNotifier>();
builder.Services.AddSingleton<InventarioActualizadoNotifier>();
builder.Services.AddScoped<ModelosServices>();
builder.Services.AddScoped<VehiculosServices>();
builder.Services.AddScoped<ClientesServices>();
builder.Services.AddScoped<ProveedoresServices>();
builder.Services.AddScoped<RepuestosServices>();
builder.Services.AddScoped<ComprasRepuestosServices>();
builder.Services.AddScoped<VentasRepuestosServices>();
builder.Services.AddScoped<VentasVehiculosServices>();
builder.Services.AddScoped<GarantiasServices>();
builder.Services.AddScoped<SegurosServices>();
var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapControllers();

app.Run();
