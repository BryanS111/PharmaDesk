using FarmaDesk.DataAccess;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace FarmaDesk.DataAccess.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261211062000_SyncProductSchema")]
public partial class SyncProductSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        DropColumnIfExists(migrationBuilder, "Precio_Compra_Unidad");
        DropColumnIfExists(migrationBuilder, "Precio_Venta_Unidad");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        AddColumnIfMissing(migrationBuilder, "Precio_Compra_Unidad");
        AddColumnIfMissing(migrationBuilder, "Precio_Venta_Unidad");
    }

    private static void DropColumnIfExists(MigrationBuilder migrationBuilder, string columnName)
    {
        var escapedColumnName = columnName.Replace("'", "''");
        migrationBuilder.Sql($@"
IF COL_LENGTH(N'dbo.Producto', N'{escapedColumnName}') IS NOT NULL
BEGIN
    DECLARE @constraintName sysname;
    SELECT @constraintName = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON c.default_object_id = dc.object_id
    WHERE c.object_id = OBJECT_ID(N'dbo.Producto')
      AND c.name = N'{escapedColumnName}';

    IF @constraintName IS NOT NULL
        EXEC(N'ALTER TABLE [dbo].[Producto] DROP CONSTRAINT [' + @constraintName + N']');

    ALTER TABLE [dbo].[Producto] DROP COLUMN [{columnName}];
END");
    }

    private static void AddColumnIfMissing(MigrationBuilder migrationBuilder, string columnName)
    {
        migrationBuilder.Sql($@"
IF COL_LENGTH(N'dbo.Producto', N'{columnName}') IS NULL
BEGIN
    ALTER TABLE [dbo].[Producto]
    ADD [{columnName}] decimal(18,2) NOT NULL
        CONSTRAINT [DF_Producto_{columnName}] DEFAULT (0);
END");
    }
}
