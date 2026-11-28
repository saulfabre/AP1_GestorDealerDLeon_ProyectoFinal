using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AsociarRepuestosAProveedores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProveedoresRepuestos",
                columns: table => new
                {
                    ProveedoresProveedorId = table.Column<int>(type: "int", nullable: false),
                    RepuestosRepuestoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProveedoresRepuestos", x => new { x.ProveedoresProveedorId, x.RepuestosRepuestoId });
                    table.ForeignKey(
                        name: "FK_ProveedoresRepuestos_Proveedores_ProveedoresProveedorId",
                        column: x => x.ProveedoresProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "ProveedorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProveedoresRepuestos_Repuestos_RepuestosRepuestoId",
                        column: x => x.RepuestosRepuestoId,
                        principalTable: "Repuestos",
                        principalColumn: "RepuestoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProveedoresRepuestos_RepuestosRepuestoId",
                table: "ProveedoresRepuestos",
                column: "RepuestosRepuestoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProveedoresRepuestos");
        }
    }
}
