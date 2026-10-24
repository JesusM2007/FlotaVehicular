using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// SEED MAESTRO DE CATÁLOGOS (HasData).
/// Datos pequeños, estables y con IDs fijos: forman parte del modelo, viajan
/// dentro de las migraciones y llegan a TODOS los ambientes (incluido el de la
/// defensa). Son los catálogos de clasificación, no los datos operativos:
/// esos van en DevelopmentSeeder.
///
/// CONTEXTO: Sistema de Gestión de Mantenimiento de Infraestructura
/// Tecnológica para Vigilancia Digital 24/7. La empresa monitorea cámaras de
/// seguridad, alarmas y accesos de condominios, comercios y empresas; su data
/// center debe estar disponible siempre para recibir video, guardar
/// grabaciones y alertar ante incidentes.
/// </summary>
internal static class CatalogSeeder
{
    /// <summary>
    /// Punto de entrada invocado desde AppDbContext.OnModelCreating.
    /// El orden respeta las dependencias entre catálogos.
    /// </summary>
    public static void SeedCatalogs(this ModelBuilder modelBuilder)
    {
        // 1) Catálogos simples (sin dependencias)
        FillTableEstadoActivoEstadoOrdenRol(modelBuilder);

        // 2) Catálogos de clasificación
        FillTableCategoriaActivo(modelBuilder);
        FillTableEspecialidad(modelBuilder);

        // 3) Catálogos con dependencias (van después de su FK)
        FillTableTipoMantenimiento(modelBuilder);
    }

    /// <summary>
    /// Catálogos simples sin dependencias entre sí: EstadoActivo, EstadoOrden, Rol.
    /// </summary>
    private static void FillTableEstadoActivoEstadoOrdenRol(ModelBuilder modelBuilder)
    {
        // Los cuatro estados mínimos exigidos para un activo (rubro C20).
        modelBuilder.Entity<EstadoActivo>().HasData(
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoOperativo, Nombre = "Operativo" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoEnMantenimiento, Nombre = "En Mantenimiento" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoFueraDeServicio, Nombre = "Fuera de Servicio" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoDadoDeBaja, Nombre = "Dado de Baja" }
        );

        modelBuilder.Entity<EstadoOrden>().HasData(
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenSolicitada, Nombre = "Solicitada" },
            new EstadoOrden { IdEstadoOrden = 2, Nombre = "En Diagnóstico" },
            new EstadoOrden { IdEstadoOrden = 3, Nombre = "En Ejecución" },
            new EstadoOrden { IdEstadoOrden = 4, Nombre = "Cerrada" }
        );

        modelBuilder.Entity<Rol>().HasData(
            new Rol { IdRol = SeedIds.RolAdministrador, Nombre = "Administrador", Descripcion = "Gestiona el inventario de infraestructura tecnológica, los catálogos y las solicitudes de mantenimiento." },
            new Rol { IdRol = SeedIds.RolSupervisor, Nombre = "Supervisor", Descripcion = "Revisa y prioriza las solicitudes de mantenimiento del centro de monitoreo." },
            new Rol { IdRol = SeedIds.RolTecnico, Nombre = "Técnico", Descripcion = "Ejecuta las intervenciones de mantenimiento sobre los activos asignados." }
        );
    }

    /// <summary>
    /// CategoriaActivo: catálogo de clasificación de activos (IDs fijos).
    /// IntervaloMantenimientoHoras es el parámetro de mantenimiento preventivo
    /// asociado; MargenAvisoHoras es el COLCHÓN con el que se le avisa al
    /// supervisor. Los intervalos reflejan criticidad 24/7: los equipos que
    /// sostienen la grabación continua exigen revisiones más frecuentes.
    /// </summary>
    private static void FillTableCategoriaActivo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaActivo>().HasData(
            new CategoriaActivo
            {
                IdCategoriaActivo = 1,
                Nombre = "Servidores de Videovigilancia",
                Descripcion = "NVR, DVR y servidores de monitoreo que reciben y graban las señales de video de las cámaras del centro de monitoreo.",
                IntervaloMantenimientoHoras = 500m,
                MargenAvisoHoras = 60m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 2,
                Nombre = "Almacenamiento y Discos",
                Descripcion = "NAS y discos empresariales que respaldan las grabaciones; su redundancia protege la retención de video.",
                IntervaloMantenimientoHoras = 400m,
                MargenAvisoHoras = 48m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 3,
                Nombre = "Red y Conectividad",
                Descripcion = "Switches PoE, routers y firewalls que transportan el video y aseguran la comunicación con los dispositivos remotos.",
                IntervaloMantenimientoHoras = 350m,
                MargenAvisoHoras = 40m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 4,
                Nombre = "Energía y Respaldo",
                Descripcion = "UPS y generadores que garantizan la continuidad del servicio ante cortes eléctricos.",
                IntervaloMantenimientoHoras = 300m,
                MargenAvisoHoras = 36m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 5,
                Nombre = "Infraestructura Física",
                Descripcion = "Racks, bandejas y cableado estructurado que soportan y organizan el equipamiento del data center.",
                IntervaloMantenimientoHoras = 250m,
                MargenAvisoHoras = 30m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 6,
                Nombre = "Climatización de Precisión",
                Descripcion = "Aires acondicionados de precisión que mantienen la temperatura del data center dentro del rango operativo.",
                IntervaloMantenimientoHoras = 200m,
                MargenAvisoHoras = 24m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 7,
                Nombre = "Dispositivos de Campo",
                Descripcion = "Cámaras IP y equipos remotos distribuidos en los sitios monitoreados.",
                IntervaloMantenimientoHoras = 150m,
                MargenAvisoHoras = 20m
            }
        );
    }

    /// <summary>
    /// Especialidad: debe sembrarse antes que TipoMantenimiento (FK IdEspecialidadRequerida).
    /// Las seis especialidades del contexto de vigilancia digital 24/7.
    /// </summary>
    private static void FillTableEspecialidad(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { IdEspecialidad = 1, Nombre = "Videovigilancia CCTV/IP", Descripcion = "Atiende cámaras, NVR, DVR, calidad de imagen y grabaciones." },
            new Especialidad { IdEspecialidad = 2, Nombre = "Redes y Conectividad", Descripcion = "Atiende switches, routers, cableado y comunicación de cámaras." },
            new Especialidad { IdEspecialidad = 3, Nombre = "Servidores y Almacenamiento", Descripcion = "Atiende servidores de monitoreo, NAS, discos y retención de video." },
            new Especialidad { IdEspecialidad = 4, Nombre = "Energía y UPS", Descripcion = "Atiende UPS, baterías, protección eléctrica y pruebas de respaldo." },
            new Especialidad { IdEspecialidad = 5, Nombre = "Climatización de Infraestructura", Descripcion = "Atiende aire acondicionado, ventilación y temperatura del rack." },
            new Especialidad { IdEspecialidad = 6, Nombre = "Ciberseguridad de Sistemas de Vigilancia", Descripcion = "Atiende accesos, credenciales, firmware y protección de red." }
        );
    }

    /// <summary>
    /// TipoMantenimiento: depende de Especialidad (FK IdEspecialidadRequerida).
    /// Cada tipo responde a una intervención real del contexto: discos con
    /// alertas SMART, baterías de UPS, filtros del aire de precisión, switches
    /// PoE que alimentan cámaras, cableado, generador y firmware.
    /// </summary>
    private static void FillTableTipoMantenimiento(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoMantenimiento>().HasData(
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 1,
                IdEspecialidadRequerida = 3,      // Servidores y Almacenamiento
                Nombre = "Limpieza Interna de Servidores",
                Descripcion = "Limpieza interna del servidor, revisión de ventiladores y verificación de temperatura de componentes.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 2,
                IdEspecialidadRequerida = 3,      // Servidores y Almacenamiento
                Nombre = "Revisión o Sustitución de Discos",
                Descripcion = "Revisión o sustitución de discos duros con alertas SMART para preservar la redundancia de las grabaciones.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 3,
                IdEspecialidadRequerida = 4,      // Energía y UPS
                Nombre = "Prueba de Autonomía de UPS",
                Descripcion = "Sustitución de baterías de UPS y prueba de autonomía eléctrica simulando un corte del suministro.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 4,
                IdEspecialidadRequerida = 5,      // Climatización de Infraestructura
                Nombre = "Climatización del Data Center",
                Descripcion = "Limpieza de filtros del aire acondicionado de precisión y revisión de temperatura del rack.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 5,
                IdEspecialidadRequerida = 2,      // Redes y Conectividad
                Nombre = "Sustitución de Switch Defectuoso",
                Descripcion = "Actualización o sustitución física de switch PoE defectuoso para restaurar la alimentación y transmisión de cámaras.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 6,
                IdEspecialidadRequerida = 2,      // Redes y Conectividad
                Nombre = "Revisión de Cableado Estructurado",
                Descripcion = "Revisión de cableado estructurado, conectores y certificación de enlaces del data center.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 7,
                IdEspecialidadRequerida = 4,      // Energía y UPS
                Nombre = "Prueba de Generador Eléctrico",
                Descripcion = "Prueba del generador eléctrico de respaldo con verificación de arranque automático y niveles de combustible.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 8,
                IdEspecialidadRequerida = 6,      // Ciberseguridad de Sistemas de Vigilancia
                Nombre = "Actualización de Firmware y Seguridad",
                Descripcion = "Actualización de firmware de cámaras y NVR, rotación de credenciales y revisión de accesos de la plataforma.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 9,
                IdEspecialidadRequerida = 1,      // Videovigilancia CCTV/IP
                Nombre = "Corrección de Transmisión de Cámaras",
                Descripcion = "Diagnóstico de cámaras que dejan de transmitir: alimentación PoE, enfoque, calidad de imagen y grabación.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 10,
                IdEspecialidadRequerida = 3,      // Servidores y Almacenamiento
                Nombre = "Verificación de Retención de Video",
                Descripcion = "Verificación de la retención de grabaciones sobre NAS y NVR: redundancia RAID, cuotas y respaldos.",
                Modalidad = "Preventivo"
            }
        );
    }
}
