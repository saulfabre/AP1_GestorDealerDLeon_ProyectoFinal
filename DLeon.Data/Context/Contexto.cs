using DLeon.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Data.Context;

public class Contexto(DbContextOptions<Contexto> options) : DbContext(options)
{
    public DbSet<Modelos> Modelos => Set<Modelos>();
    public DbSet<Vehiculos> Vehiculos => Set<Vehiculos>();
    public DbSet<Proveedores> Proveedores => Set<Proveedores>();
    public DbSet<Repuestos> Repuestos => Set<Repuestos>();
    public DbSet<Clientes> Clientes => Set<Clientes>();
    public DbSet<ComprasRepuestos> ComprasRepuestos => Set<ComprasRepuestos>();
    public DbSet<ComprasRepuestosDetalles> ComprasRepuestosDetalles => Set<ComprasRepuestosDetalles>();
    public DbSet<VentasRepuestos> VentasRepuestos => Set<VentasRepuestos>();
    public DbSet<VentasRepuestosDetalles> VentasRepuestosDetalles => Set<VentasRepuestosDetalles>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Modelos>()
            .HasIndex(modelo => new { modelo.Marca, modelo.Nombre })
            .IsUnique();

        modelBuilder.Entity<Vehiculos>()
            .HasIndex(vehiculo => vehiculo.Matricula)
            .IsUnique();

        modelBuilder.Entity<Vehiculos>()
            .Property(vehiculo => vehiculo.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Repuestos>()
            .Property(repuesto => repuesto.PrecioVenta)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ComprasRepuestos>()
            .Property(compra => compra.NumeroFactura)
            .HasMaxLength(50);

        modelBuilder.Entity<ComprasRepuestos>()
            .Property(compra => compra.Observacion)
            .HasMaxLength(500);

        modelBuilder.Entity<ComprasRepuestos>()
            .Property(compra => compra.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ComprasRepuestosDetalles>()
            .Property(detalle => detalle.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentasRepuestos>()
            .Property(venta => venta.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentasRepuestosDetalles>()
            .Property(detalle => detalle.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ComprasRepuestos>()
            .HasOne(compra => compra.Proveedor)
            .WithMany()
            .HasForeignKey(compra => compra.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ComprasRepuestosDetalles>()
            .HasOne(detalle => detalle.Repuesto)
            .WithMany()
            .HasForeignKey(detalle => detalle.RepuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VentasRepuestos>()
            .HasOne(venta => venta.Cliente)
            .WithMany()
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VentasRepuestosDetalles>()
            .HasOne(detalle => detalle.Repuesto)
            .WithMany()
            .HasForeignKey(detalle => detalle.RepuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vehiculos>()
            .HasOne(vehiculo => vehiculo.Modelo)
            .WithMany(modelo => modelo.Vehiculos)
            .HasForeignKey(vehiculo => vehiculo.ModeloId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
