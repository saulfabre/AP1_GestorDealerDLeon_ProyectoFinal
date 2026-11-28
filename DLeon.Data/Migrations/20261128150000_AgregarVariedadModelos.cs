using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarVariedadModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO [dbo].[Modelos] ([Marca], [Nombre], [Activo])
                SELECT datos.[Marca], datos.[Nombre], 1
                FROM (VALUES
                    (N'Toyota', N'Yaris'),
                    (N'Toyota', N'Hilux'),
                    (N'Honda', N'HR-V'),
                    (N'Honda', N'Pilot'),
                    (N'Hyundai', N'Santa Fe'),
                    (N'Kia', N'Sorento'),
                    (N'Nissan', N'Altima'),
                    (N'Nissan', N'Rogue'),
                    (N'Mitsubishi', N'Montero Sport'),
                    (N'Mazda', N'Mazda 3'),
                    (N'Mazda', N'CX-5'),
                    (N'Chevrolet', N'Malibu'),
                    (N'Chevrolet', N'Tahoe'),
                    (N'Chevrolet', N'Silverado'),
                    (N'Ford', N'Focus'),
                    (N'Ford', N'Escape'),
                    (N'Ford', N'Explorer')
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
                    (N'Toyota', N'Yaris'),
                    (N'Toyota', N'Hilux'),
                    (N'Honda', N'HR-V'),
                    (N'Honda', N'Pilot'),
                    (N'Hyundai', N'Santa Fe'),
                    (N'Kia', N'Sorento'),
                    (N'Nissan', N'Altima'),
                    (N'Nissan', N'Rogue'),
                    (N'Mitsubishi', N'Montero Sport'),
                    (N'Mazda', N'Mazda 3'),
                    (N'Mazda', N'CX-5'),
                    (N'Chevrolet', N'Malibu'),
                    (N'Chevrolet', N'Tahoe'),
                    (N'Chevrolet', N'Silverado'),
                    (N'Ford', N'Focus'),
                    (N'Ford', N'Escape'),
                    (N'Ford', N'Explorer')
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
