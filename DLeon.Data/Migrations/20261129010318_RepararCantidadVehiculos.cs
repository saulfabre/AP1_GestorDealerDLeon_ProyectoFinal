using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class RepararCantidadVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'dbo.Vehiculos', N'Cantidad') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[Vehiculos]
                    ADD [Cantidad] int NOT NULL
                        CONSTRAINT [DF_Vehiculos_Cantidad] DEFAULT (1);
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
