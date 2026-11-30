using DLeon.Data.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Tests.Infraestructura;

/// <summary>
/// Base de datos SQLite en memoria, nueva para cada prueba.
/// xUnit crea una instancia de la clase de prueba por cada [Fact], así que cada prueba
/// empieza con la base vacía y no depende del orden ni de otras pruebas.
/// Implementa IDbContextFactory para pasarse directo a los servicios, igual que en la app.
/// </summary>
public sealed class BaseDatosPrueba : IDbContextFactory<Contexto>, IDisposable
{
    private readonly SqliteConnection conexion;
    private readonly DbContextOptions<Contexto> opciones;

    public BaseDatosPrueba()
    {
        // La base en memoria vive mientras la conexión esté abierta.
        conexion = new SqliteConnection("DataSource=:memory:");
        conexion.Open();

        opciones = new DbContextOptionsBuilder<Contexto>()
            .UseSqlite(conexion)
            .Options;

        using var contexto = CreateDbContext();
        contexto.Database.EnsureCreated();
    }

    public Contexto CreateDbContext() => new ContextoPrueba(opciones);

    public Task<Contexto> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(CreateDbContext());

    public void Dispose() => conexion.Dispose();

    /// <summary>
    /// Ajusta lo que SQLite no soporta del modelo de SQL Server:
    /// las secuencias y las sumas/ordenamientos de columnas decimal.
    /// Las reglas del modelo (llaves, relaciones, índices únicos) no cambian.
    /// </summary>
    private sealed class ContextoPrueba(DbContextOptions<Contexto> options) : Contexto(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var secuencia in modelBuilder.Model.GetSequences().ToList())
                modelBuilder.Model.RemoveSequence(secuencia.Name, secuencia.Schema);

            foreach (var propiedad in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(entidad => entidad.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                propiedad.SetProviderClrType(typeof(double));
            }
        }
    }
}
