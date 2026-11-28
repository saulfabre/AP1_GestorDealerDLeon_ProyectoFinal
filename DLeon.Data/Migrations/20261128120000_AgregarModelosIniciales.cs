using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModelosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO [dbo].[Modelos] ([Marca], [Nombre], [Activo])
                SELECT datos.[Marca], datos.[Nombre], 1
                FROM (VALUES
                    (N'Toyota', N'Corolla'),
                    (N'Toyota', N'Camry'),
                    (N'Toyota', N'RAV4'),
                    (N'Honda', N'Civic'),
                    (N'Honda', N'Accord'),
                    (N'Honda', N'CR-V'),
                    (N'Hyundai', N'Elantra'),
                    (N'Hyundai', N'Tucson'),
                    (N'Kia', N'K5'),
                    (N'Kia', N'Sportage'),
                    (N'Nissan', N'Sentra'),
                    (N'Nissan', N'Frontier'),
                    (N'Mitsubishi', N'Lancer'),
                    (N'Mitsubishi', N'Outlander')
                ) AS datos ([Marca], [Nombre])
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM [dbo].[Modelos] AS existente
                    WHERE existente.[Marca] = datos.[Marca]
                      AND existente.[Nombre] = datos.[Nombre]
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE modelo
                FROM [dbo].[Modelos] AS modelo
                INNER JOIN (VALUES
                    (N'Toyota', N'Corolla'),
                    (N'Toyota', N'Camry'),
                    (N'Toyota', N'RAV4'),
                    (N'Honda', N'Civic'),
                    (N'Honda', N'Accord'),
                    (N'Honda', N'CR-V'),
                    (N'Hyundai', N'Elantra'),
                    (N'Hyundai', N'Tucson'),
                    (N'Kia', N'K5'),
                    (N'Kia', N'Sportage'),
                    (N'Nissan', N'Sentra'),
                    (N'Nissan', N'Frontier'),
                    (N'Mitsubishi', N'Lancer'),
                    (N'Mitsubishi', N'Outlander')
                ) AS inicial ([Marca], [Nombre])
                    ON modelo.[Marca] = inicial.[Marca]
                   AND modelo.[Nombre] = inicial.[Nombre]
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM [dbo].[Vehiculos] AS vehiculo
                    WHERE vehiculo.[ModeloId] = modelo.[ModeloId]
                );
                """);
        }
    }
}
