using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarFechaAltaActivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRegistro",
                table: "Activo",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaRegistro",
                table: "Activo");
        }
    }
}
