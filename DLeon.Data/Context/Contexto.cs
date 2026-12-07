using DLeon.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Data.Context;

public class Contexto(DbContextOptions<Contexto> options) : IdentityDbContext<UsuarioAplicacion>(options)
{
    public DbSet<Conversacion> Conversaciones { get; set; }
    public DbSet<ParticipanteConversacion> ParticipantesConversacion { get; set; }
    public DbSet<MensajeChat> MensajesChat { get; set; }
    public DbSet<Modelos> Modelos { get; set; }
    public DbSet<Vehiculos> Vehiculos { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<Repuestos> Repuestos { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<ComprasRepuestos> ComprasRepuestos { get; set; }
    public DbSet<ComprasRepuestosDetalles> ComprasRepuestosDetalles { get; set; }
    public DbSet<ComprasVehiculos> ComprasVehiculos { get; set; }
    public DbSet<ComprasVehiculosDetalles> ComprasVehiculosDetalles { get; set; }
    public DbSet<VentasRepuestos> VentasRepuestos { get; set; }
    public DbSet<VentasRepuestosDetalles> VentasRepuestosDetalles { get; set; }
    public DbSet<VentasVehiculos> VentasVehiculos { get; set; }
    public DbSet<VentasVehiculosDetalles> VentasVehiculosDetalles { get; set; }
    public DbSet<Garantias> Garantias { get; set; }
    public DbSet<Seguros> Seguros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UsuarioAplicacion>().Property(usuario => usuario.ImagenPerfil).HasMaxLength(500);
        modelBuilder.Entity<Conversacion>().HasIndex(conversacion => conversacion.ClavePrivada).IsUnique();
        modelBuilder.Entity<Conversacion>().Property(conversacion => conversacion.ClavePrivada).HasMaxLength(450);
        modelBuilder.Entity<ParticipanteConversacion>().HasIndex(participante => new { participante.ConversacionId, participante.UsuarioId }).IsUnique();
        modelBuilder.Entity<ParticipanteConversacion>().HasOne(participante => participante.Conversacion).WithMany(conversacion => conversacion.Participantes).HasForeignKey(participante => participante.ConversacionId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ParticipanteConversacion>().HasOne<UsuarioAplicacion>().WithMany().HasForeignKey(participante => participante.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MensajeChat>().HasIndex(mensaje => new { mensaje.ConversacionId, mensaje.EnviadoEnUtc });
        modelBuilder.Entity<MensajeChat>().Property(mensaje => mensaje.Contenido).HasMaxLength(4000).IsRequired();
        modelBuilder.Entity<MensajeChat>().HasOne(mensaje => mensaje.Conversacion).WithMany(conversacion => conversacion.Mensajes).HasForeignKey(mensaje => mensaje.ConversacionId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MensajeChat>().HasOne<UsuarioAplicacion>().WithMany().HasForeignKey(mensaje => mensaje.RemitenteId).OnDelete(DeleteBehavior.Restrict);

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

        modelBuilder.Entity<Garantias>()
            .HasOne(garantia => garantia.Venta)
            .WithMany()
            .HasForeignKey(garantia => garantia.VentaVehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Seguros>()
            .HasOne(seguro => seguro.Venta)
            .WithMany()
            .HasForeignKey(seguro => seguro.VentaId)
            .HasPrincipalKey(venta => venta.VentaVehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Seguros>()
            .Property(seguro => seguro.Monto)
            .HasPrecision(18, 2);
    }
}
