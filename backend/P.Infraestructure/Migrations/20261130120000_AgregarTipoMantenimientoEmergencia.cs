using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using P.Infraestructure.Data;

namespace P.Infraestructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261130120000_AgregarTipoMantenimientoEmergencia")]
public partial class AgregarTipoMantenimientoEmergencia : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "TipoMantenimiento",
            columns: ["IdTipoMantenimiento", "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre"],
            columnTypes: ["int", "nvarchar(500)", "int", "nvarchar(20)", "nvarchar(100)"],
            values: [11, "Atención inmediata de fallas que comprometen la seguridad o la operación del vehículo.", 1, "Emergencia", "Atención de Emergencia"]);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "TipoMantenimiento",
            keyColumn: "IdTipoMantenimiento",
            keyColumnType: "int",
            keyValue: 11);
    }
}
