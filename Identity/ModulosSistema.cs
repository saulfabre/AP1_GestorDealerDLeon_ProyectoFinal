namespace AP1_GestorDealer_ProyectoFinal.Identity;

public record ModuloSistema(string Clave, string Nombre, string Icono, string Ruta, string Grupo);

/// <summary>
/// Módulos del sistema que el administrador puede habilitar o deshabilitar para el rol Empleado.
/// La clave se usa como nombre de política: [Authorize(Policy = ModulosSistema.Politica + "Clave")].
/// </summary>
public static class ModulosSistema
{
    public const string Politica = "Modulo:";
    public const string TipoClaim = "Modulo";

    public const string Dashboard = "Dashboard";
    public const string Vehiculos = "Vehiculos";
    public const string Modelos = "Modelos";
    public const string Catalogo = "Catalogo";
    public const string VentasVehiculos = "VentasVehiculos";
    public const string Garantias = "Garantias";
    public const string Seguros = "Seguros";
    public const string Proveedores = "Proveedores";
    public const string Clientes = "Clientes";
    public const string Repuestos = "Repuestos";
    public const string ComprasRepuestos = "ComprasRepuestos";
    public const string VentasRepuestos = "VentasRepuestos";
    public const string Mensajes = "Mensajes";

    public static readonly IReadOnlyList<ModuloSistema> Todos =
    [
        new(Dashboard, "Dashboard", "bi-speedometer2", "/", "General"),
        new(Vehiculos, "Vehículos", "bi-car-front", "/Vehiculos/Index", "Vehículos"),
        new(Modelos, "Modelos", "bi-grid-1x2", "/Modelos/Index", "Vehículos"),
        new(Catalogo, "Catálogo", "bi-collection", "/Vehiculos/Catalogo", "Vehículos"),
        new(VentasVehiculos, "Ventas de vehículos", "bi-receipt", "/VentasVehiculos/Index", "Vehículos"),
        new(Garantias, "Garantías", "bi-shield-check", "/Garantias/Index", "Servicios"),
        new(Seguros, "Seguros", "bi-shield-lock", "/Seguros/Index", "Servicios"),
        new(Proveedores, "Proveedores", "bi-buildings", "/Proveedores/Index", "Registros"),
        new(Clientes, "Clientes", "bi-people", "/Clientes/Index", "Registros"),
        new(Repuestos, "Repuestos", "bi-gear", "/Repuestos/Index", "Registros"),
        new(ComprasRepuestos, "Compras de repuestos", "bi-cart-plus", "/ComprasRepuestos/Index", "Repuestos"),
        new(VentasRepuestos, "Ventas de repuestos", "bi-cart-check", "/VentasRepuestos/Index", "Repuestos"),
        new(Mensajes, "Mensajes", "bi-chat-dots", "/Mensajes", "General"),
    ];
}
