using Microsoft.EntityFrameworkCore;

namespace DLeon.Data.Context;

public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options)
    {
    }

    public DbSet<Vehiculos> Vehiculos { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<Repuestos> Repuestos { get; set; }
    public DbSet<ComprasRepuestos> ComprasRepuestos { get; set; }
    public DbSet<ComprasRepuestosDetalles> ComprasRepuestosDetalles { get; set; }
    public DbSet<VentasRepuestos> VentasRepuestos { get; set; }
    public DbSet<VentasRepuestosDetalles> VentasRepuestosDetalles { get; set; }
    public DbSet<Models.Modelos> Modelos => Set<Models.Modelos>();
    public DbSet<Models.Vehiculos> Vehiculos => Set<Models.Vehiculos>();
    public DbSet<Models.Proveedores> Proveedores => Set<Models.Proveedores>();
    public DbSet<Models.Repuestos> Repuestos => Set<Models.Repuestos>();
    public DbSet<Models.Clientes> Clientes => Set<Models.Clientes>();
    public DbSet<Models.ComprasRepuestos> ComprasRepuestos => Set<Models.ComprasRepuestos>();
    public DbSet<Models.ComprasRepuestosDetalles> ComprasRepuestosDetalles => Set<Models.ComprasRepuestosDetalles>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Models.Modelos>()
            .HasIndex(m => new { m.Marca, m.Nombre })
            .IsUnique();

        modelBuilder.Entity<Models.Vehiculos>()
            .HasIndex(v => v.Matricula)
            .IsUnique();

        modelBuilder.Entity<Models.Vehiculos>()
            .Property(v => v.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Models.Repuestos>()
            .Property(r => r.PrecioVenta)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Models.ComprasRepuestos>()
            .Property(c => c.NumeroFactura)
            .HasMaxLength(50);

        modelBuilder.Entity<Models.ComprasRepuestos>()
            .Property(c => c.Observacion)
            .HasMaxLength(500);

        modelBuilder.Entity<Models.ComprasRepuestos>()
            .Property(c => c.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Models.ComprasRepuestosDetalles>()
            .Property(d => d.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Models.ComprasRepuestos>()
            .HasOne(c => c.Proveedor)
            .WithMany()
            .HasForeignKey(c => c.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Models.ComprasRepuestosDetalles>()
            .HasOne(d => d.Repuesto)
            .WithMany()
            .HasForeignKey(d => d.RepuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Models.Vehiculos>()
            .HasOne(v => v.Modelo)
            .WithMany(m => m.Vehiculos)
            .HasForeignKey(v => v.ModeloId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
