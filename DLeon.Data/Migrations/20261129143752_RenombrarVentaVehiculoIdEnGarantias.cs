using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarVentaVehiculoIdEnGarantias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Garantias_VentasVehiculos_VentaId",
                table: "Garantias");

            migrationBuilder.RenameColumn(
                name: "VentaId",
                table: "Garantias",
                newName: "VentaVehiculoId");

            migrationBuilder.RenameIndex(
                name: "IX_Garantias_VentaId",
                table: "Garantias",
                newName: "IX_Garantias_VentaVehiculoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Garantias_VentasVehiculos_VentaVehiculoId",
                table: "Garantias",
                column: "VentaVehiculoId",
                principalTable: "VentasVehiculos",
                principalColumn: "VentaVehiculoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Garantias_VentasVehiculos_VentaVehiculoId",
                table: "Garantias");

            migrationBuilder.RenameColumn(
                name: "VentaVehiculoId",
                table: "Garantias",
                newName: "VentaId");

            migrationBuilder.RenameIndex(
                name: "IX_Garantias_VentaVehiculoId",
                table: "Garantias",
                newName: "IX_Garantias_VentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Garantias_VentasVehiculos_VentaId",
                table: "Garantias",
                column: "VentaId",
                principalTable: "VentasVehiculos",
                principalColumn: "VentaVehiculoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
