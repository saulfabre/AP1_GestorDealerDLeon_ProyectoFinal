using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class RestablecerSecuenciaFacturasVentasVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (
                    SELECT 1 FROM sys.sequences
                    WHERE name = N'NumeroFacturaVehiculoSequence'
                      AND SCHEMA_NAME(schema_id) = N'dbo')
                BEGIN
                    DECLARE @siguiente bigint = 1;
                    IF OBJECT_ID(N'dbo.VentasVehiculos', N'U') IS NOT NULL
                    BEGIN
                        SELECT @siguiente = COALESCE(
                            MAX(TRY_CONVERT(bigint, SUBSTRING(NumeroFactura, 3, 50))), 0) + 1
                        FROM dbo.VentasVehiculos
                        WHERE NumeroFactura LIKE N'A-%';
                    END;

                    DECLARE @sql nvarchar(max) =
                        N'CREATE SEQUENCE dbo.NumeroFacturaVehiculoSequence AS bigint START WITH '
                        + CONVERT(nvarchar(30), @siguiente) + N' INCREMENT BY 1;';
                    EXEC sys.sp_executesql @sql;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "NumeroFacturaVehiculoSequence");
        }
    }
}
