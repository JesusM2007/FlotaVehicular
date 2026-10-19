using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalogosYDatosOperativos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo");

            migrationBuilder.AddColumn<bool>(
                name: "Eliminado",
                table: "Activo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Activo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.InsertData(
                table: "CategoriaActivo",
                columns: new[] { "IdCategoriaActivo", "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[,]
                {
                    { 1, "Equipos de control numérico computerizado para mecanizado de piezas de alta precisión.", 250m, 30m, "Máquina CNC" },
                    { 2, "Centros de mecanizado vertical y horizontal con cambiador automático de herramientas.", 200m, 24m, "Centro de Maquinado" },
                    { 3, "Compresores de tornillo y de pistón para la red de aire comprimido de la planta.", 400m, 48m, "Compresor" },
                    { 4, "Bombas y unidades de potencia hidráulica que mueven los sistemas de prensado.", 300m, 36m, "Bomba Hidráulica" },
                    { 5, "Hornos de tratamiento térmico y de secado para el proceso de acabado de piezas.", 500m, 60m, "Horno Industrial" },
                    { 6, "Cintas transportadoras y rodillos de traslado entre estaciones de trabajo.", 150m, 20m, "Transportador" },
                    { 7, "Rectificadoras de superficie, bancada y cilíndricas para el acabado de tolerancias.", 260m, 30m, "Rectificadora" },
                    { 8, "Tornos paralelos y CN con avance automático para mecanizado de barras y bujes.", 220m, 25m, "Torno Mecánico" },
                    { 9, "Sierras de cinta y sierras automáticas para corte de perfiles metálicos.", 180m, 20m, "Sierra Industrial" },
                    { 10, "Grupos electrógenos de respaldo para continuité operativa ante falla del suministro.", 350m, 40m, "Generador Eléctrico" }
                });

            migrationBuilder.InsertData(
                table: "Especialidad",
                columns: new[] { "IdEspecialidad", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Ajuste de servos, husillos, sistemas de backlash y calibración de ejes de máquinas CNC.", "Mecánica CNC" },
                    { 2, "Tableros, motores, variadores de frecuencia, protecciones y puesta a tierra.", "Electricidad Industrial" },
                    { 3, "Planes de lubricación, cambio de filtros y control del desgaste por fricción.", "Lubricación" },
                    { 4, "Red de aire comprimido, válvulas, cilindros, purgadores y unidades de tratamiento.", "Neumática" },
                    { 5, "Bombas, válvulas, mangueras, filtros de retorno y control de presión en sistemas hidráulicos.", "Hidráulica" },
                    { 6, "Soldadura de tungsteno con protección de gas para reparación de estructuras y carcasas.", "Soldadura TIG" },
                    { 7, "Sistemas de refrigeración por compresión, circuitos de refrigerante y control de temperatura.", "Refrigeración Industrial" },
                    { 8, "Programación de PLC, diagnóstico de redes industriales y ajuste de sensores.", "Automatización y PLC" },
                    { 9, "Medición de vibración, análisis de espectro y detección temprana de fallas mecánicas.", "Análisis de Vibraciones" },
                    { 10, "Muestreo y análisis de aceite para monitorear desgaste y contaminación en equipos rotativos.", "Analítica de Aceites" }
                });

            migrationBuilder.InsertData(
                table: "EstadoActivo",
                columns: new[] { "IdEstadoActivo", "Nombre" },
                values: new object[,]
                {
                    { 1, "Operativo" },
                    { 2, "En Mantenimiento" },
                    { 3, "Fuera de Servicio" },
                    { 4, "Dado de Baja" }
                });

            migrationBuilder.InsertData(
                table: "EstadoOrden",
                columns: new[] { "IdEstadoOrden", "Nombre" },
                values: new object[,]
                {
                    { 1, "Solicitada" },
                    { 2, "En Diagnóstico" },
                    { 3, "En Ejecución" },
                    { 4, "Cerrada" }
                });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "IdRol", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Gestiona el inventario, los catálogos y las solicitudes de mantenimiento.", "Administrador" },
                    { 2, "Revisa y prioriza las solicitudes de mantenimiento de la planta.", "Supervisor" },
                    { 3, "Ejecuta las intervenciones de mantenimiento sobre los activos asignados.", "Técnico" }
                });

            migrationBuilder.InsertData(
                table: "TipoMantenimiento",
                columns: new[] { "IdTipoMantenimiento", "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[,]
                {
                    { 1, "Inspección, ajuste de backlash, lubricación de guías y verificación de herramental según horas acumuladas.", 1, "Preventivo", "Preventivo Mecánico CNC" },
                    { 2, "Reparación de averías en husillos, ejes, servos y sistema de cambio automático de herramientas.", 1, "Correctivo", "Correctivo Mecánico CNC" },
                    { 3, "Apretado de conexiones, limpieza de tableros, prueba de protecciones y verificación de aislamiento.", 2, "Preventivo", "Preventivo Eléctrico" },
                    { 4, "Diagnóstico y reparación de motores, sensores, variadores y fallas de arranque en equipos.", 2, "Correctivo", "Correctivo Eléctrico" },
                    { 5, "Reemplazo de filtros de aire, aceite y combustible, y verificación de niveles en puntos de engrase.", 3, "Preventivo", "Preventivo de Lubricación" },
                    { 6, "Cambio de filtros de retorno y succión, verificación de presiones y reemplazo de mangueras.", 5, "Correctivo", "Mantenimiento Hidráulico" },
                    { 7, "Carga de refrigerante, limpieza de condensadores y control de presiones de alta y baja.", 7, "Correctivo", "Mantenimiento de Refrigeración" },
                    { 8, "Revisión integral de la lógica de control, sensores, alarmas y redundancias de la línea.", 8, "Preventivo", "Mantenimiento Preventivo Global" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo");

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "EstadoActivo",
                keyColumn: "IdEstadoActivo",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadoActivo",
                keyColumn: "IdEstadoActivo",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EstadoActivo",
                keyColumn: "IdEstadoActivo",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EstadoActivo",
                keyColumn: "IdEstadoActivo",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EstadoOrden",
                keyColumn: "IdEstadoOrden",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "Eliminado",
                table: "Activo");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Activo");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo",
                column: "Nombre");
        }
    }
}
