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
    public DbSet<ComprasVehiculos> ComprasVehiculos => Set<ComprasVehiculos>();
    public DbSet<ComprasVehiculosDetalles> ComprasVehiculosDetalles => Set<ComprasVehiculosDetalles>();
    public DbSet<VentasRepuestos> VentasRepuestos => Set<VentasRepuestos>();
    public DbSet<VentasRepuestosDetalles> VentasRepuestosDetalles => Set<VentasRepuestosDetalles>();
    public DbSet<VentasVehiculos> VentasVehiculos => Set<VentasVehiculos>();
    public DbSet<VentasVehiculosDetalles> VentasVehiculosDetalles => Set<VentasVehiculosDetalles>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<long>("NumeroFacturaVehiculoSequence")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.Entity<Modelos>()
            .HasIndex(modelo => new { modelo.Marca, modelo.Nombre })
            .IsUnique();

        modelBuilder.Entity<Vehiculos>()
            .HasIndex(vehiculo => vehiculo.Matricula)
            .IsUnique();

        modelBuilder.Entity<Vehiculos>()
            .Property(vehiculo => vehiculo.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Vehiculos>()
            .Property(vehiculo => vehiculo.Cantidad)
            .HasDefaultValue(1);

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

        modelBuilder.Entity<ComprasVehiculos>()
            .Property(compra => compra.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ComprasVehiculosDetalles>()
            .Property(detalle => detalle.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ComprasVehiculosDetalles>()
            .Property(detalle => detalle.Cantidad)
            .HasDefaultValue(1);

        modelBuilder.Entity<VentasRepuestos>()
            .Property(venta => venta.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentasRepuestosDetalles>()
            .Property(detalle => detalle.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentasVehiculos>()
            .Property(venta => venta.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentasVehiculos>()
            .Property(venta => venta.ArchivoFactura)
            .HasMaxLength(500);

        modelBuilder.Entity<VentasVehiculosDetalles>()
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

        modelBuilder.Entity<ComprasVehiculos>()
            .HasOne(compra => compra.Proveedor)
            .WithMany()
            .HasForeignKey(compra => compra.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ComprasVehiculosDetalles>()
            .HasOne(detalle => detalle.Vehiculo)
            .WithMany()
            .HasForeignKey(detalle => detalle.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ComprasVehiculosDetalles>()
            .HasOne(detalle => detalle.Compra)
            .WithMany(compra => compra.Detalles)
            .HasForeignKey(detalle => detalle.CompraVehiculoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VentasRepuestos>()
            .HasOne(venta => venta.Cliente)
            .WithMany()
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VentasRepuestosDetalles>()
            .HasOne(detalle => detalle.Repuesto)
            .WithMany()
            .HasForeignKey(detalle => detalle.RepuestoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VentasVehiculos>()
            .HasOne(venta => venta.Cliente)
            .WithMany()
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VentasVehiculosDetalles>()
            .HasOne(detalle => detalle.Venta)
            .WithMany(venta => venta.Detalles)
            .HasForeignKey(detalle => detalle.VentaVehiculoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VentasVehiculosDetalles>()
            .HasOne(detalle => detalle.Vehiculo)
            .WithMany()
            .HasForeignKey(detalle => detalle.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vehiculos>()
            .HasOne(vehiculo => vehiculo.Modelo)
            .WithMany(modelo => modelo.Vehiculos)
            .HasForeignKey(vehiculo => vehiculo.ModeloId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
