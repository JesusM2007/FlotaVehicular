using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class VincularHistorialActivoConOrden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdOrdenMantenimiento",
                table: "HistorialEstadoActivo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdOrdenMantenimiento",
                table: "HistorialEstadoActivo",
                column: "IdOrdenMantenimiento");

            migrationBuilder.AddForeignKey(
                name: "FK_HistorialEstadoActivo_OrdenMantenimiento_IdOrdenMantenimiento",
                table: "HistorialEstadoActivo",
                column: "IdOrdenMantenimiento",
                principalTable: "OrdenMantenimiento",
                principalColumn: "IdOrdenMantenimiento",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistorialEstadoActivo_OrdenMantenimiento_IdOrdenMantenimiento",
                table: "HistorialEstadoActivo");

            migrationBuilder.DropIndex(
                name: "IX_HistorialEstadoActivo_IdOrdenMantenimiento",
                table: "HistorialEstadoActivo");

            migrationBuilder.DropColumn(
                name: "IdOrdenMantenimiento",
                table: "HistorialEstadoActivo");
        }
    }
}
