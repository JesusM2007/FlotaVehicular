using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class CompletarEstadosOrdenAvance2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 2,
                column: "Nombre",
                value: "Diagnosticada");

            migrationBuilder.UpdateData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 4,
                column: "Nombre",
                value: "Completada");

            migrationBuilder.InsertData(
                table: "EstadoOrden",
                columns: new[] { "IdEstadoOrden", "Nombre" },
                values: new object[,]
                {
                    { 5, "Aprobada" },
                    { 6, "En Espera de Repuesto" },
                    { 7, "Rechazada" },
                    { 8, "Cancelada" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 2,
                column: "Nombre",
                value: "En Diagnóstico");

            migrationBuilder.UpdateData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 4,
                column: "Nombre",
                value: "Cerrada");
        }
    }
}
