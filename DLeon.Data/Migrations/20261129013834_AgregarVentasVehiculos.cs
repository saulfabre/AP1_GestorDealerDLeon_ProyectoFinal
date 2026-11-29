using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarVentasVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VentasVehiculos",
                columns: table => new
                {
                    VentaVehiculoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumeroFactura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentasVehiculos", x => x.VentaVehiculoId);
                    table.ForeignKey(
                        name: "FK_VentasVehiculos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "ClienteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentasVehiculosDetalles",
                columns: table => new
                {
                    DetalleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaVehiculoId = table.Column<int>(type: "int", nullable: false),
                    VehiculoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentasVehiculosDetalles", x => x.DetalleId);
                    table.ForeignKey(
                        name: "FK_VentasVehiculosDetalles_Vehiculos_VehiculoId",
                        column: x => x.VehiculoId,
                        principalTable: "Vehiculos",
                        principalColumn: "VehiculoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentasVehiculosDetalles_VentasVehiculos_VentaVehiculoId",
                        column: x => x.VentaVehiculoId,
                        principalTable: "VentasVehiculos",
                        principalColumn: "VentaVehiculoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VentasVehiculos_ClienteId",
                table: "VentasVehiculos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_VentasVehiculosDetalles_VehiculoId",
                table: "VentasVehiculosDetalles",
                column: "VehiculoId");

            migrationBuilder.CreateIndex(
                name: "IX_VentasVehiculosDetalles_VentaVehiculoId",
                table: "VentasVehiculosDetalles",
                column: "VentaVehiculoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VentasVehiculosDetalles");

            migrationBuilder.DropTable(
                name: "VentasVehiculos");
        }
    }
}
