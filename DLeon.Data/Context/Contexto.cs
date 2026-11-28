using Microsoft.EntityFrameworkCore;
using DLeon.Data.Models;

namespace DLeon.Data.Context;

public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options)
    {
    }

    public DbSet<Modelos> Modelos { get; set; }
    public DbSet<Vehiculos> Vehiculos { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<Repuestos> Repuestos { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<ComprasRepuestos> ComprasRepuestos { get; set; }
    public DbSet<ComprasRepuestosDetalles> ComprasRepuestosDetalles { get; set; }
    public DbSet<VentasRepuestos> VentasRepuestos { get; set; }
    public DbSet<VentasRepuestosDetalles> VentasRepuestosDetalles { get; set; }
}
