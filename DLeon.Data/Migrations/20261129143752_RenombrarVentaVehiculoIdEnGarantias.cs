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
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.Garantias', 'VentaId') IS NOT NULL
                   AND COL_LENGTH('dbo.Garantias', 'VentaVehiculoId') IS NULL
                BEGIN
                    DECLARE @foreignKey sysname;
                    SELECT @foreignKey = [name]
                    FROM sys.foreign_keys
                    WHERE parent_object_id = OBJECT_ID('dbo.Garantias');

                    IF @foreignKey IS NOT NULL
                    BEGIN
                        DECLARE @sql nvarchar(max) = N'ALTER TABLE dbo.Garantias DROP CONSTRAINT ' + QUOTENAME(@foreignKey);
                        EXEC sp_executesql @sql;
                    END;

                    EXEC sp_rename 'dbo.Garantias.VentaId', 'VentaVehiculoId', 'COLUMN';

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Garantias') AND name = 'IX_Garantias_VentaId')
                        EXEC sp_rename 'dbo.Garantias.IX_Garantias_VentaId', 'IX_Garantias_VentaVehiculoId', 'INDEX';
                END;

                IF COL_LENGTH('dbo.Garantias', 'VentaVehiculoId') IS NOT NULL
                   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Garantias_VentasVehiculos_VentaVehiculoId')
                    ALTER TABLE dbo.Garantias ADD CONSTRAINT FK_Garantias_VentasVehiculos_VentaVehiculoId
                        FOREIGN KEY (VentaVehiculoId) REFERENCES dbo.VentasVehiculos(VentaVehiculoId) ON DELETE NO ACTION;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.Garantias', 'VentaVehiculoId') IS NOT NULL
                   AND COL_LENGTH('dbo.Garantias', 'VentaId') IS NULL
                BEGIN
                    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Garantias_VentasVehiculos_VentaVehiculoId')
                        ALTER TABLE dbo.Garantias DROP CONSTRAINT FK_Garantias_VentasVehiculos_VentaVehiculoId;

                    EXEC sp_rename 'dbo.Garantias.VentaVehiculoId', 'VentaId', 'COLUMN';

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Garantias') AND name = 'IX_Garantias_VentaVehiculoId')
                        EXEC sp_rename 'dbo.Garantias.IX_Garantias_VentaVehiculoId', 'IX_Garantias_VentaId', 'INDEX';

                    ALTER TABLE dbo.Garantias ADD CONSTRAINT FK_Garantias_VentasVehiculos_VentaId
                        FOREIGN KEY (VentaId) REFERENCES dbo.VentasVehiculos(VentaVehiculoId) ON DELETE NO ACTION;
                END;
                """);
        }
    }
}
