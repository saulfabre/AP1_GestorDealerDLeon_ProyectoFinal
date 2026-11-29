using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarCantidadComprasVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'dbo.ComprasVehiculosDetalles', N'Cantidad') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[ComprasVehiculosDetalles]
                    ADD [Cantidad] int NOT NULL
                        CONSTRAINT [DF_ComprasVehiculosDetalles_Cantidad] DEFAULT (1);
                END;

                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [object_id] = OBJECT_ID(N'dbo.ComprasVehiculosDetalles')
                      AND [name] = N'IX_ComprasVehiculosDetalles_VehiculoId'
                      AND [is_unique] = 1
                )
                BEGIN
                    DROP INDEX [IX_ComprasVehiculosDetalles_VehiculoId]
                    ON [dbo].[ComprasVehiculosDetalles];
                END;

                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [object_id] = OBJECT_ID(N'dbo.ComprasVehiculosDetalles')
                      AND [name] = N'IX_ComprasVehiculosDetalles_VehiculoId'
                )
                BEGIN
                    CREATE INDEX [IX_ComprasVehiculosDetalles_VehiculoId]
                    ON [dbo].[ComprasVehiculosDetalles] ([VehiculoId]);
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [object_id] = OBJECT_ID(N'dbo.ComprasVehiculosDetalles')
                      AND [name] = N'IX_ComprasVehiculosDetalles_VehiculoId'
                      AND [is_unique] = 0
                )
                BEGIN
                    DROP INDEX [IX_ComprasVehiculosDetalles_VehiculoId]
                    ON [dbo].[ComprasVehiculosDetalles];
                END;

                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [object_id] = OBJECT_ID(N'dbo.ComprasVehiculosDetalles')
                      AND [name] = N'IX_ComprasVehiculosDetalles_VehiculoId'
                )
                BEGIN
                    IF EXISTS (
                        SELECT [VehiculoId]
                        FROM [dbo].[ComprasVehiculosDetalles]
                        GROUP BY [VehiculoId]
                        HAVING COUNT(*) > 1
                    )
                    BEGIN
                        THROW 50001, 'Cannot restore the unique VehiculoId index while duplicate rows exist.', 1;
                    END;

                    CREATE UNIQUE INDEX [IX_ComprasVehiculosDetalles_VehiculoId]
                    ON [dbo].[ComprasVehiculosDetalles] ([VehiculoId]);
                END;
                """);
        }
    }
}
