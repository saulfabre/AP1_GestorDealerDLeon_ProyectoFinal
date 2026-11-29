using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations;

public partial class AgregarComprasVehiculos : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ComprasVehiculos",
            columns: table => new
            {
                CompraVehiculoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProveedorId = table.Column<int>(type: "int", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                NumeroFactura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Observacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComprasVehiculos", x => x.CompraVehiculoId);
                table.ForeignKey(
                    name: "FK_ComprasVehiculos_Proveedores_ProveedorId",
                    column: x => x.ProveedorId,
                    principalTable: "Proveedores",
                    principalColumn: "ProveedorId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ComprasVehiculosDetalles",
            columns: table => new
            {
                DetalleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CompraVehiculoId = table.Column<int>(type: "int", nullable: false),
                VehiculoId = table.Column<int>(type: "int", nullable: false),
                Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComprasVehiculosDetalles", x => x.DetalleId);
                table.ForeignKey(
                    name: "FK_ComprasVehiculosDetalles_ComprasVehiculos_CompraVehiculoId",
                    column: x => x.CompraVehiculoId,
                    principalTable: "ComprasVehiculos",
                    principalColumn: "CompraVehiculoId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ComprasVehiculosDetalles_Vehiculos_VehiculoId",
                    column: x => x.VehiculoId,
                    principalTable: "Vehiculos",
                    principalColumn: "VehiculoId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ComprasVehiculos_ProveedorId",
            table: "ComprasVehiculos",
            column: "ProveedorId");

        migrationBuilder.CreateIndex(
            name: "IX_ComprasVehiculosDetalles_CompraVehiculoId",
            table: "ComprasVehiculosDetalles",
            column: "CompraVehiculoId");

        migrationBuilder.CreateIndex(
            name: "IX_ComprasVehiculosDetalles_VehiculoId",
            table: "ComprasVehiculosDetalles",
            column: "VehiculoId",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ComprasVehiculosDetalles");
        migrationBuilder.DropTable(name: "ComprasVehiculos");
    }
}
