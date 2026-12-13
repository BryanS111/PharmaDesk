using FarmaDesk.DataAccess;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace FarmaDesk.DataAccess.Migrations;

[DbContext(typeof(AppDBContext))]
[Migration("20261211061000_AddCashRegisterStates")]
public partial class AddCashRegisterStates : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM [Estado] WHERE [ID_Estado] = 3) INSERT INTO [Estado] ([ID_Estado], [Descripcion], [Estado]) VALUES (3, 'Caja abierta', 'Abierta');");
        migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM [Estado] WHERE [ID_Estado] = 4) INSERT INTO [Estado] ([ID_Estado], [Descripcion], [Estado]) VALUES (4, 'Caja cerrada', 'Cerrada');");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DELETE FROM [Estado] WHERE [ID_Estado] IN (3, 4) AND NOT EXISTS (SELECT 1 FROM [Caja] WHERE [ID_Estado] IN (3, 4));");
    }
}
