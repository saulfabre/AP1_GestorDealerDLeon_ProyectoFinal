using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjustarColumnasSeguros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[dbo].[Seguros]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Seguros]
    (
        [SeguroId] int IDENTITY(1,1) NOT NULL,
        [VentaId] int NOT NULL,
        [Aseguradora] nvarchar(max) NOT NULL,
        [NumeroPoliza] nvarchar(max) NOT NULL,
        [TipoCobertura] nvarchar(max) NOT NULL,
        [FechaInicio] date NOT NULL,
        [FechaFin] date NOT NULL,
        [Monto] decimal(18,2) NOT NULL,
        [Observacion] nvarchar(max) NOT NULL,
        [Estado] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Seguros] PRIMARY KEY ([SeguroId]),
        CONSTRAINT [FK_Seguros_VentasVehiculos_VentaId]
            FOREIGN KEY ([VentaId]) REFERENCES [dbo].[VentasVehiculos] ([VentaVehiculoId]) ON DELETE NO ACTION
    );

    CREATE INDEX [IX_Seguros_VentaId] ON [dbo].[Seguros] ([VentaId]);
END
ELSE
BEGIN
    ALTER TABLE [dbo].[Seguros] ALTER COLUMN [NumeroPoliza] nvarchar(max) NOT NULL;
    ALTER TABLE [dbo].[Seguros] ALTER COLUMN [Aseguradora] nvarchar(max) NOT NULL;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NumeroPoliza",
                table: "Seguros",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Aseguradora",
                table: "Seguros",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
