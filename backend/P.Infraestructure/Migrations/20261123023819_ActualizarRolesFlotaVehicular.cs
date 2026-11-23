using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarRolesFlotaVehicular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Diagnostica órdenes, asigna técnicos y gestiona mantenimientos.", "Coordinador/Técnico" });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 3,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Registra solicitudes y consulta sus órdenes.", "Solicitante/Consulta" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Prioriza solicitudes, coordina el taller y asigna trabajos de mantenimiento.", "Supervisor" });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 3,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Ejecuta intervenciones de mantenimiento sobre los vehículos asignados.", "Técnico" });
        }
    }
}
