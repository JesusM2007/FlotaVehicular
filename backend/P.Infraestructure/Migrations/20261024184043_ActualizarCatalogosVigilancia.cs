using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarCatalogosVigilancia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Conserva los catalogos anteriores que puedan tener registros relacionados.
            // En una base nueva solo se crean los catalogos del modelo actual.

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 1,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "NVR, DVR y servidores de monitoreo que reciben y graban las señales de video de las cámaras del centro de monitoreo.", 500m, 60m, "Servidores de Videovigilancia" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 2,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "NAS y discos empresariales que respaldan las grabaciones; su redundancia protege la retención de video.", 400m, 48m, "Almacenamiento y Discos" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 3,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Switches PoE, routers y firewalls que transportan el video y aseguran la comunicación con los dispositivos remotos.", 350m, 40m, "Red y Conectividad" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 4,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "UPS y generadores que garantizan la continuidad del servicio ante cortes eléctricos.", "Energía y Respaldo" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 5,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Racks, bandejas y cableado estructurado que soportan y organizan el equipamiento del data center.", 250m, 30m, "Infraestructura Física" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 6,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Aires acondicionados de precisión que mantienen la temperatura del data center dentro del rango operativo.", 200m, 24m, "Climatización de Precisión" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 7,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Cámaras IP y equipos remotos distribuidos en los sitios monitoreados.", 150m, 20m, "Dispositivos de Campo" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 1,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende cámaras, NVR, DVR, calidad de imagen y grabaciones.", "Videovigilancia CCTV/IP" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 2,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende switches, routers, cableado y comunicación de cámaras.", "Redes y Conectividad" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 3,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende servidores de monitoreo, NAS, discos y retención de video.", "Servidores y Almacenamiento" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 4,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende UPS, baterías, protección eléctrica y pruebas de respaldo.", "Energía y UPS" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 5,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende aire acondicionado, ventilación y temperatura del rack.", "Climatización de Infraestructura" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 6,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Atiende accesos, credenciales, firmware y protección de red.", "Ciberseguridad de Sistemas de Vigilancia" });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 1,
                column: "Descripcion",
                value: "Gestiona el inventario de infraestructura tecnológica, los catálogos y las solicitudes de mantenimiento.");

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2,
                column: "Descripcion",
                value: "Revisa y prioriza las solicitudes de mantenimiento del centro de monitoreo.");

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 1,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Limpieza interna del servidor, revisión de ventiladores y verificación de temperatura de componentes.", 3, "Limpieza Interna de Servidores" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 2,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Revisión o sustitución de discos duros con alertas SMART para preservar la redundancia de las grabaciones.", 3, "Revisión o Sustitución de Discos" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 3,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Sustitución de baterías de UPS y prueba de autonomía eléctrica simulando un corte del suministro.", 4, "Prueba de Autonomía de UPS" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 4,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Limpieza de filtros del aire acondicionado de precisión y revisión de temperatura del rack.", 5, "Preventivo", "Climatización del Data Center" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 5,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Actualización o sustitución física de switch PoE defectuoso para restaurar la alimentación y transmisión de cámaras.", 2, "Correctivo", "Sustitución de Switch Defectuoso" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 6,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Revisión de cableado estructurado, conectores y certificación de enlaces del data center.", 2, "Preventivo", "Revisión de Cableado Estructurado" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 7,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Prueba del generador eléctrico de respaldo con verificación de arranque automático y niveles de combustible.", 4, "Preventivo", "Prueba de Generador Eléctrico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 8,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Actualización de firmware de cámaras y NVR, rotación de credenciales y revisión de accesos de la plataforma.", 6, "Actualización de Firmware y Seguridad" });

            migrationBuilder.InsertData(
                table: "TipoMantenimiento",
                columns: new[] { "IdTipoMantenimiento", "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[,]
                {
                    { 9, "Diagnóstico de cámaras que dejan de transmitir: alimentación PoE, enfoque, calidad de imagen y grabación.", 1, "Correctivo", "Corrección de Transmisión de Cámaras" },
                    { 10, "Verificación de la retención de grabaciones sobre NAS y NVR: redundancia RAID, cuotas y respaldos.", 3, "Preventivo", "Verificación de Retención de Video" }
                });

            // Los registros antiguos se retiran solo cuando ninguna fila los utiliza.
            migrationBuilder.Sql("""
                DELETE c FROM [CategoriaActivo] AS c
                WHERE c.[IdCategoriaActivo] IN (8, 9, 10)
                  AND NOT EXISTS (SELECT 1 FROM [Activo] AS a WHERE a.[IdCategoriaActivo] = c.[IdCategoriaActivo]);

                DELETE e FROM [Especialidad] AS e
                WHERE e.[IdEspecialidad] IN (7, 8, 9, 10)
                  AND NOT EXISTS (SELECT 1 FROM [TecnicoEspecialidad] AS te WHERE te.[IdEspecialidad] = e.[IdEspecialidad])
                  AND NOT EXISTS (SELECT 1 FROM [TipoMantenimiento] AS tm WHERE tm.[IdEspecialidadRequerida] = e.[IdEspecialidad]);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [CategoriaActivo] WHERE [IdCategoriaActivo] = 8)
                    INSERT INTO [CategoriaActivo] VALUES (8, N'Torno Mecánico', N'Tornos paralelos y CN con avance automático para mecanizado de barras y bujes.', 220, 25);
                IF NOT EXISTS (SELECT 1 FROM [CategoriaActivo] WHERE [IdCategoriaActivo] = 9)
                    INSERT INTO [CategoriaActivo] VALUES (9, N'Sierra Industrial', N'Sierras de cinta y sierras automáticas para corte de perfiles metálicos.', 180, 20);
                IF NOT EXISTS (SELECT 1 FROM [CategoriaActivo] WHERE [IdCategoriaActivo] = 10)
                    INSERT INTO [CategoriaActivo] VALUES (10, N'Generador Eléctrico', N'Grupos electrógenos de respaldo para continuité operativa ante falla del suministro.', 350, 40);

                IF NOT EXISTS (SELECT 1 FROM [Especialidad] WHERE [IdEspecialidad] = 7)
                    INSERT INTO [Especialidad] VALUES (7, N'Refrigeración Industrial', N'Sistemas de refrigeración por compresión, circuitos de refrigerante y control de temperatura.');
                IF NOT EXISTS (SELECT 1 FROM [Especialidad] WHERE [IdEspecialidad] = 8)
                    INSERT INTO [Especialidad] VALUES (8, N'Automatización y PLC', N'Programación de PLC, diagnóstico de redes industriales y ajuste de sensores.');
                IF NOT EXISTS (SELECT 1 FROM [Especialidad] WHERE [IdEspecialidad] = 9)
                    INSERT INTO [Especialidad] VALUES (9, N'Análisis de Vibraciones', N'Medición de vibración, análisis de espectro y detección temprana de fallas mecánicas.');
                IF NOT EXISTS (SELECT 1 FROM [Especialidad] WHERE [IdEspecialidad] = 10)
                    INSERT INTO [Especialidad] VALUES (10, N'Analítica de Aceites', N'Muestreo y análisis de aceite para monitorear desgaste y contaminación en equipos rotativos.');
                """);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 1,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Equipos de control numérico computerizado para mecanizado de piezas de alta precisión.", 250m, 30m, "Máquina CNC" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 2,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Centros de mecanizado vertical y horizontal con cambiador automático de herramientas.", 200m, 24m, "Centro de Maquinado" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 3,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Compresores de tornillo y de pistón para la red de aire comprimido de la planta.", 400m, 48m, "Compresor" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 4,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Bombas y unidades de potencia hidráulica que mueven los sistemas de prensado.", "Bomba Hidráulica" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 5,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Hornos de tratamiento térmico y de secado para el proceso de acabado de piezas.", 500m, 60m, "Horno Industrial" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 6,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Cintas transportadoras y rodillos de traslado entre estaciones de trabajo.", 150m, 20m, "Transportador" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 7,
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "Rectificadoras de superficie, bancada y cilíndricas para el acabado de tolerancias.", 260m, 30m, "Rectificadora" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 1,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Ajuste de servos, husillos, sistemas de backlash y calibración de ejes de máquinas CNC.", "Mecánica CNC" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 2,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Tableros, motores, variadores de frecuencia, protecciones y puesta a tierra.", "Electricidad Industrial" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 3,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Planes de lubricación, cambio de filtros y control del desgaste por fricción.", "Lubricación" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 4,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Red de aire comprimido, válvulas, cilindros, purgadores y unidades de tratamiento.", "Neumática" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 5,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Bombas, válvulas, mangueras, filtros de retorno y control de presión en sistemas hidráulicos.", "Hidráulica" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 6,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Soldadura de tungsteno con protección de gas para reparación de estructuras y carcasas.", "Soldadura TIG" });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 1,
                column: "Descripcion",
                value: "Gestiona el inventario, los catálogos y las solicitudes de mantenimiento.");

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2,
                column: "Descripcion",
                value: "Revisa y prioriza las solicitudes de mantenimiento de la planta.");

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 1,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Inspección, ajuste de backlash, lubricación de guías y verificación de herramental según horas acumuladas.", 1, "Preventivo Mecánico CNC" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 2,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Reparación de averías en husillos, ejes, servos y sistema de cambio automático de herramientas.", 1, "Correctivo Mecánico CNC" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 3,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Apretado de conexiones, limpieza de tableros, prueba de protecciones y verificación de aislamiento.", 2, "Preventivo Eléctrico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 4,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Diagnóstico y reparación de motores, sensores, variadores y fallas de arranque en equipos.", 2, "Correctivo", "Correctivo Eléctrico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 5,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Reemplazo de filtros de aire, aceite y combustible, y verificación de niveles en puntos de engrase.", 3, "Preventivo", "Preventivo de Lubricación" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 6,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Cambio de filtros de retorno y succión, verificación de presiones y reemplazo de mangueras.", 5, "Correctivo", "Mantenimiento Hidráulico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 7,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Carga de refrigerante, limpieza de condensadores y control de presiones de alta y baja.", 7, "Correctivo", "Mantenimiento de Refrigeración" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 8,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Revisión integral de la lógica de control, sensores, alarmas y redundancias de la línea.", 8, "Mantenimiento Preventivo Global" });
        }
    }
}
