using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ContextoFlotaVehicular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HorasAcumuladas",
                table: "LecturaUsoActivo",
                newName: "KilometrajeAcumulado");

            migrationBuilder.RenameColumn(
                name: "MargenAvisoHoras",
                table: "CategoriaActivo",
                newName: "MargenAvisoKilometros");

            migrationBuilder.RenameColumn(
                name: "IntervaloMantenimientoHoras",
                table: "CategoriaActivo",
                newName: "IntervaloMantenimientoKilometros");

            migrationBuilder.RenameColumn(
                name: "NumeroSerie",
                table: "Activo",
                newName: "Vin");

            migrationBuilder.RenameColumn(
                name: "IntervaloMantenimientoHoras",
                table: "Activo",
                newName: "KilometrajeUltimoPreventivo");

            migrationBuilder.RenameColumn(
                name: "HorasUsoUltimoPreventivo",
                table: "Activo",
                newName: "IntervaloMantenimientoKilometros");

            migrationBuilder.AddColumn<int>(
                name: "Anio",
                table: "Activo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Placa",
                table: "Activo",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoCombustible",
                table: "Activo",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 1,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Vehículos livianos para traslados administrativos y supervisión.", 10000m, 1000m, "Automóviles" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 2,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Vehículos de trabajo para personal, herramientas y carga liviana.", 8000m, 800m, "Pickups" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 3,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Unidades para transporte colectivo de personal.", 7500m, 750m, "Microbuses" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 4,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Unidades de alta capacidad para transporte regular de pasajeros.", 6000m, 600m, "Autobuses" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 5,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Vehículos de carga para distribución urbana y regional.", 7000m, 700m, "Camiones Livianos" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 6,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Unidades de carga pesada con mantenimiento reforzado.", 5000m, 500m, "Camiones Pesados" });

            migrationBuilder.UpdateData(
                table: "CategoriaActivo",
                keyColumn: "IdCategoriaActivo",
                keyValue: 7,
                columns: new[] { "Descripcion", "IntervaloMantenimientoKilometros", "MargenAvisoKilometros", "Nombre" },
                values: new object[] { "Vehículos de dos ruedas para mensajería y operación.", 4000m, 400m, "Motocicletas" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 1,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Motor, transmisión, suspensión y dirección.", "Mecánica Automotriz" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 2,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Batería, alternador, arranque, sensores y diagnóstico electrónico.", "Electricidad y Electrónica Automotriz" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 3,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Frenos, amortiguadores, dirección y tren delantero.", "Frenos y Suspensión" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 4,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Inyección, turbo, combustible y emisiones de motores diésel.", "Motores Diésel" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 5,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Montaje, balanceo, alineación, rotación y desgaste de neumáticos.", "Llantas y Alineación" });

            migrationBuilder.UpdateData(
                table: "Especialidad",
                keyColumn: "IdEspecialidad",
                keyValue: 6,
                columns: new[] { "Descripcion", "Nombre" },
                values: new object[] { "Diagnóstico y reparación de climatización vehicular.", "Aire Acondicionado Vehicular" });

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 1,
                column: "Descripcion",
                value: "Gestiona la flota vehicular, los catálogos, los usuarios y las órdenes de mantenimiento.");

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 2,
                column: "Descripcion",
                value: "Prioriza solicitudes, coordina el taller y asigna trabajos de mantenimiento.");

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 3,
                column: "Descripcion",
                value: "Ejecuta intervenciones de mantenimiento sobre los vehículos asignados.");

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 1,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Cambio de aceite y filtros e inspección general por kilometraje.", 1, "Servicio Preventivo General" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 2,
                columns: new[] { "Descripcion", "Modalidad", "Nombre" },
                values: new object[] { "Inspección de pastillas, discos, tambores, líquido y líneas.", "Preventivo", "Revisión del Sistema de Frenos" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 3,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Alineación, balanceo y rotación programada de llantas.", 5, "Alineación, Balanceo y Rotación" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 4,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Diagnóstico de batería, alternador, arranque, luces y sensores.", 2, "Correctivo", "Diagnóstico Eléctrico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 5,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Diagnóstico y reparación de fallas mecánicas del motor.", 1, "Reparación de Motor" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 6,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Limpieza y calibración de inyectores y sistema de combustible.", 4, "Servicio de Inyección Diésel" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 7,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Prueba de presión, detección de fugas y recarga de refrigerante.", 6, "Servicio de Aire Acondicionado" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 8,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Sustitución de amortiguadores, bujes, rótulas y dirección.", 3, "Correctivo", "Reparación de Suspensión" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 9,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Reemplazo de neumáticos por desgaste, daño o vencimiento.", 5, "Sustitución de Llantas" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 10,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Revisión integral de luces, frenos, dirección, fluidos y seguridad.", 1, "Inspección Técnica de Seguridad" });

            migrationBuilder.CreateIndex(
                name: "IX_Activo_Placa",
                table: "Activo",
                column: "Placa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activo_Vin",
                table: "Activo",
                column: "Vin",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Activo_Placa",
                table: "Activo");

            migrationBuilder.DropIndex(
                name: "IX_Activo_Vin",
                table: "Activo");

            migrationBuilder.DropColumn(
                name: "Anio",
                table: "Activo");

            migrationBuilder.DropColumn(
                name: "Placa",
                table: "Activo");

            migrationBuilder.DropColumn(
                name: "TipoCombustible",
                table: "Activo");

            migrationBuilder.RenameColumn(
                name: "KilometrajeAcumulado",
                table: "LecturaUsoActivo",
                newName: "HorasAcumuladas");

            migrationBuilder.RenameColumn(
                name: "MargenAvisoKilometros",
                table: "CategoriaActivo",
                newName: "MargenAvisoHoras");

            migrationBuilder.RenameColumn(
                name: "IntervaloMantenimientoKilometros",
                table: "CategoriaActivo",
                newName: "IntervaloMantenimientoHoras");

            migrationBuilder.RenameColumn(
                name: "Vin",
                table: "Activo",
                newName: "NumeroSerie");

            migrationBuilder.RenameColumn(
                name: "KilometrajeUltimoPreventivo",
                table: "Activo",
                newName: "IntervaloMantenimientoHoras");

            migrationBuilder.RenameColumn(
                name: "IntervaloMantenimientoKilometros",
                table: "Activo",
                newName: "HorasUsoUltimoPreventivo");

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
                columns: new[] { "Descripcion", "IntervaloMantenimientoHoras", "MargenAvisoHoras", "Nombre" },
                values: new object[] { "UPS y generadores que garantizan la continuidad del servicio ante cortes eléctricos.", 300m, 36m, "Energía y Respaldo" });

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
                table: "Rol",
                keyColumn: "IdRol",
                keyValue: 3,
                column: "Descripcion",
                value: "Ejecuta las intervenciones de mantenimiento sobre los activos asignados.");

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
                columns: new[] { "Descripcion", "Modalidad", "Nombre" },
                values: new object[] { "Revisión o sustitución de discos duros con alertas SMART para preservar la redundancia de las grabaciones.", "Correctivo", "Revisión o Sustitución de Discos" });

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
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Actualización o sustitución física de switch PoE defectuoso para restaurar la alimentación y transmisión de cámaras.", 2, "Sustitución de Switch Defectuoso" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 6,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Revisión de cableado estructurado, conectores y certificación de enlaces del data center.", 2, "Revisión de Cableado Estructurado" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 7,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Prueba del generador eléctrico de respaldo con verificación de arranque automático y niveles de combustible.", 4, "Prueba de Generador Eléctrico" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 8,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Modalidad", "Nombre" },
                values: new object[] { "Actualización de firmware de cámaras y NVR, rotación de credenciales y revisión de accesos de la plataforma.", 6, "Preventivo", "Actualización de Firmware y Seguridad" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 9,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Diagnóstico de cámaras que dejan de transmitir: alimentación PoE, enfoque, calidad de imagen y grabación.", 1, "Corrección de Transmisión de Cámaras" });

            migrationBuilder.UpdateData(
                table: "TipoMantenimiento",
                keyColumn: "IdTipoMantenimiento",
                keyValue: 10,
                columns: new[] { "Descripcion", "IdEspecialidadRequerida", "Nombre" },
                values: new object[] { "Verificación de la retención de grabaciones sobre NAS y NVR: redundancia RAID, cuotas y respaldos.", 3, "Verificación de Retención de Video" });
        }
    }
}
