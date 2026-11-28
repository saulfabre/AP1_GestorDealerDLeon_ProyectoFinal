using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlinearModeloContexto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComprasRepuestos_Proveedores_ProveedorId",
                table: "ComprasRepuestos");

            migrationBuilder.DropForeignKey(
                name: "FK_ComprasRepuestosDetalles_Repuestos_RepuestoId",
                table: "ComprasRepuestosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Modelos_ModeloId",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_Matricula",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Modelos_Marca_Nombre",
                table: "Modelos");

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "ComprasRepuestos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NumeroFactura",
                table: "ComprasRepuestos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasRepuestos_Proveedores_ProveedorId",
                table: "ComprasRepuestos",
                column: "ProveedorId",
                principalTable: "Proveedores",
                principalColumn: "ProveedorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasRepuestosDetalles_Repuestos_RepuestoId",
                table: "ComprasRepuestosDetalles",
                column: "RepuestoId",
                principalTable: "Repuestos",
                principalColumn: "RepuestoId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Modelos_ModeloId",
                table: "Vehiculos",
                column: "ModeloId",
                principalTable: "Modelos",
                principalColumn: "ModeloId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComprasRepuestos_Proveedores_ProveedorId",
                table: "ComprasRepuestos");

            migrationBuilder.DropForeignKey(
                name: "FK_ComprasRepuestosDetalles_Repuestos_RepuestoId",
                table: "ComprasRepuestosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Modelos_ModeloId",
                table: "Vehiculos");

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "ComprasRepuestos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroFactura",
                table: "ComprasRepuestos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_Matricula",
                table: "Vehiculos",
                column: "Matricula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Modelos_Marca_Nombre",
                table: "Modelos",
                columns: new[] { "Marca", "Nombre" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasRepuestos_Proveedores_ProveedorId",
                table: "ComprasRepuestos",
                column: "ProveedorId",
                principalTable: "Proveedores",
                principalColumn: "ProveedorId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasRepuestosDetalles_Repuestos_RepuestoId",
                table: "ComprasRepuestosDetalles",
                column: "RepuestoId",
                principalTable: "Repuestos",
                principalColumn: "RepuestoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Modelos_ModeloId",
                table: "Vehiculos",
                column: "ModeloId",
                principalTable: "Modelos",
                principalColumn: "ModeloId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
