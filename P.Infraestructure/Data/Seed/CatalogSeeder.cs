using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// SEED MAESTRO DE CATÁLOGOS (HasData).
/// Datos pequeños, estables y con IDs fijos: forman parte del modelo, viajan
/// dentro de las migraciones y llegan a TODOS los ambientes (incluido el de la
/// defensa). Son los catálogos de clasificación, no los datos operativos:
/// esos van en DevelopmentSeeder.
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
            new Rol { IdRol = SeedIds.RolAdministrador, Nombre = "Administrador", Descripcion = "Gestiona el inventario, los catálogos y las solicitudes de mantenimiento." },
            new Rol { IdRol = SeedIds.RolSupervisor, Nombre = "Supervisor", Descripcion = "Revisa y prioriza las solicitudes de mantenimiento de la planta." },
            new Rol { IdRol = SeedIds.RolTecnico, Nombre = "Técnico", Descripcion = "Ejecuta las intervenciones de mantenimiento sobre los activos asignados." }
        );
    }

    /// <summary>
    /// CategoriaActivo: catálogo de clasificación de activos (IDs fijos).
    /// IntervaloMantenimientoHoras es el parámetro de mantenimiento preventivo
    /// asociado; MargenAvisoHoras es el COLCHÓN que se le avisa al supervisor.
    /// </summary>
    private static void FillTableCategoriaActivo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaActivo>().HasData(
            new CategoriaActivo
            {
                IdCategoriaActivo = 1,
                Nombre = "Máquina CNC",
                Descripcion = "Equipos de control numérico computerizado para mecanizado de piezas de alta precisión.",
                IntervaloMantenimientoHoras = 250m,
                MargenAvisoHoras = 30m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 2,
                Nombre = "Centro de Maquinado",
                Descripcion = "Centros de mecanizado vertical y horizontal con cambiador automático de herramientas.",
                IntervaloMantenimientoHoras = 200m,
                MargenAvisoHoras = 24m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 3,
                Nombre = "Compresor",
                Descripcion = "Compresores de tornillo y de pistón para la red de aire comprimido de la planta.",
                IntervaloMantenimientoHoras = 400m,
                MargenAvisoHoras = 48m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 4,
                Nombre = "Bomba Hidráulica",
                Descripcion = "Bombas y unidades de potencia hidráulica que mueven los sistemas de prensado.",
                IntervaloMantenimientoHoras = 300m,
                MargenAvisoHoras = 36m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 5,
                Nombre = "Horno Industrial",
                Descripcion = "Hornos de tratamiento térmico y de secado para el proceso de acabado de piezas.",
                IntervaloMantenimientoHoras = 500m,
                MargenAvisoHoras = 60m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 6,
                Nombre = "Transportador",
                Descripcion = "Cintas transportadoras y rodillos de traslado entre estaciones de trabajo.",
                IntervaloMantenimientoHoras = 150m,
                MargenAvisoHoras = 20m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 7,
                Nombre = "Rectificadora",
                Descripcion = "Rectificadoras de superficie, bancada y cilíndricas para el acabado de tolerancias.",
                IntervaloMantenimientoHoras = 260m,
                MargenAvisoHoras = 30m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 8,
                Nombre = "Torno Mecánico",
                Descripcion = "Tornos paralelos y CN con avance automático para mecanizado de barras y bujes.",
                IntervaloMantenimientoHoras = 220m,
                MargenAvisoHoras = 25m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 9,
                Nombre = "Sierra Industrial",
                Descripcion = "Sierras de cinta y sierras automáticas para corte de perfiles metálicos.",
                IntervaloMantenimientoHoras = 180m,
                MargenAvisoHoras = 20m
            },
            new CategoriaActivo
            {
                IdCategoriaActivo = 10,
                Nombre = "Generador Eléctrico",
                Descripcion = "Grupos electrógenos de respaldo para continuité operativa ante falla del suministro.",
                IntervaloMantenimientoHoras = 350m,
                MargenAvisoHoras = 40m
            }
        );
    }

    /// <summary>
    /// Especialidad: debe sembrarse antes que TipoMantenimiento (FK IdEspecialidadRequerida).
    /// </summary>
    private static void FillTableEspecialidad(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { IdEspecialidad = 1, Nombre = "Mecánica CNC", Descripcion = "Ajuste de servos, husillos, sistemas de backlash y calibración de ejes de máquinas CNC." },
            new Especialidad { IdEspecialidad = 2, Nombre = "Electricidad Industrial", Descripcion = "Tableros, motores, variadores de frecuencia, protecciones y puesta a tierra." },
            new Especialidad { IdEspecialidad = 3, Nombre = "Lubricación", Descripcion = "Planes de lubricación, cambio de filtros y control del desgaste por fricción." },
            new Especialidad { IdEspecialidad = 4, Nombre = "Neumática", Descripcion = "Red de aire comprimido, válvulas, cilindros, purgadores y unidades de tratamiento." },
            new Especialidad { IdEspecialidad = 5, Nombre = "Hidráulica", Descripcion = "Bombas, válvulas, mangueras, filtros de retorno y control de presión en sistemas hidráulicos." },
            new Especialidad { IdEspecialidad = 6, Nombre = "Soldadura TIG", Descripcion = "Soldadura de tungsteno con protección de gas para reparación de estructuras y carcasas." },
            new Especialidad { IdEspecialidad = 7, Nombre = "Refrigeración Industrial", Descripcion = "Sistemas de refrigeración por compresión, circuitos de refrigerante y control de temperatura." },
            new Especialidad { IdEspecialidad = 8, Nombre = "Automatización y PLC", Descripcion = "Programación de PLC, diagnóstico de redes industriales y ajuste de sensores." },
            new Especialidad { IdEspecialidad = 9, Nombre = "Análisis de Vibraciones", Descripcion = "Medición de vibración, análisis de espectro y detección temprana de fallas mecánicas." },
            new Especialidad { IdEspecialidad = 10, Nombre = "Analítica de Aceites", Descripcion = "Muestreo y análisis de aceite para monitorear desgaste y contaminación en equipos rotativos." }
        );
    }

    /// <summary>
    /// TipoMantenimiento: depende de Especialidad (FK IdEspecialidadRequerida).
    /// </summary>
    private static void FillTableTipoMantenimiento(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoMantenimiento>().HasData(
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 1,
                IdEspecialidadRequerida = 1,      // Mecánica CNC
                Nombre = "Preventivo Mecánico CNC",
                Descripcion = "Inspección, ajuste de backlash, lubricación de guías y verificación de herramental según horas acumuladas.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 2,
                IdEspecialidadRequerida = 1,
                Nombre = "Correctivo Mecánico CNC",
                Descripcion = "Reparación de averías en husillos, ejes, servos y sistema de cambio automático de herramientas.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 3,
                IdEspecialidadRequerida = 2,      // Electricidad Industrial
                Nombre = "Preventivo Eléctrico",
                Descripcion = "Apretado de conexiones, limpieza de tableros, prueba de protecciones y verificación de aislamiento.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 4,
                IdEspecialidadRequerida = 2,
                Nombre = "Correctivo Eléctrico",
                Descripcion = "Diagnóstico y reparación de motores, sensores, variadores y fallas de arranque en equipos.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 5,
                IdEspecialidadRequerida = 3,      // Lubricación
                Nombre = "Preventivo de Lubricación",
                Descripcion = "Reemplazo de filtros de aire, aceite y combustible, y verificación de niveles en puntos de engrase.",
                Modalidad = "Preventivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 6,
                IdEspecialidadRequerida = 5,      // Hidráulica
                Nombre = "Mantenimiento Hidráulico",
                Descripcion = "Cambio de filtros de retorno y succión, verificación de presiones y reemplazo de mangueras.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 7,
                IdEspecialidadRequerida = 7,      // Refrigeración Industrial
                Nombre = "Mantenimiento de Refrigeración",
                Descripcion = "Carga de refrigerante, limpieza de condensadores y control de presiones de alta y baja.",
                Modalidad = "Correctivo"
            },
            new TipoMantenimiento
            {
                IdTipoMantenimiento = 8,
                IdEspecialidadRequerida = 8,      // Automatización y PLC
                Nombre = "Mantenimiento Preventivo Global",
                Descripcion = "Revisión integral de la lógica de control, sensores, alarmas y redundancias de la línea.",
                Modalidad = "Preventivo"
            }
        );
    }
}
