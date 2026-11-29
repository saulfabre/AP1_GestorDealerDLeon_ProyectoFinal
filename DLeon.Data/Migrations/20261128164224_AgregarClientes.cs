using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[dbo].[Clientes]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Clientes] (
                        [ClienteId] int IDENTITY(1,1) NOT NULL,
                        [Nombre] nvarchar(max) NOT NULL,
                        [Cedula] nvarchar(max) NOT NULL,
                        [Telefono] nvarchar(max) NOT NULL,
                        [Correo] nvarchar(max) NOT NULL,
                        [Direccion] nvarchar(max) NOT NULL,
                        [Activo] bit NOT NULL,
                        CONSTRAINT [PK_Clientes] PRIMARY KEY ([ClienteId])
                    );
                END
                """);

            migrationBuilder.CreateTable(
                name: "VentasRepuestos",
                columns: table => new
                {
                    VentaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumeroFactura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentasRepuestos", x => x.VentaId);
                    table.ForeignKey(
                        name: "FK_VentasRepuestos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "ClienteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VentasRepuestosDetalles",
                columns: table => new
                {
                    DetalleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    RepuestoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentasRepuestosDetalles", x => x.DetalleId);
                    table.ForeignKey(
                        name: "FK_VentasRepuestosDetalles_Repuestos_RepuestoId",
                        column: x => x.RepuestoId,
                        principalTable: "Repuestos",
                        principalColumn: "RepuestoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VentasRepuestosDetalles_VentasRepuestos_VentaId",
                        column: x => x.VentaId,
                        principalTable: "VentasRepuestos",
                        principalColumn: "VentaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VentasRepuestos_ClienteId",
                table: "VentasRepuestos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_VentasRepuestosDetalles_RepuestoId",
                table: "VentasRepuestosDetalles",
                column: "RepuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_VentasRepuestosDetalles_VentaId",
                table: "VentasRepuestosDetalles",
                column: "VentaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VentasRepuestosDetalles");

            migrationBuilder.DropTable(
                name: "VentasRepuestos");

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM [dbo].[__EFMigrationsHistory]
                    WHERE [MigrationId] = N'20261128174021_AgregarClientes'
                )
                AND OBJECT_ID(N'[dbo].[Clientes]', N'U') IS NOT NULL
                BEGIN
                    DROP TABLE [dbo].[Clientes];
                END
                """);
        }
    }
}
