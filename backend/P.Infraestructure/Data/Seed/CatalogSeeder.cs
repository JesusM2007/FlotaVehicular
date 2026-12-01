using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;

namespace P.Infraestructure.Data.Seed;

/// <summary>Catálogos estables del sistema de mantenimiento de flota vehicular.</summary>
internal static class CatalogSeeder
{
    public static void SeedCatalogs(this ModelBuilder modelBuilder)
    {
        FillEstadosYRoles(modelBuilder);
        FillCategorias(modelBuilder);
        FillEspecialidades(modelBuilder);
        FillTiposMantenimiento(modelBuilder);
    }

    private static void FillEstadosYRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EstadoActivo>().HasData(
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoOperativo, Nombre = "Operativo" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoEnMantenimiento, Nombre = "En Mantenimiento" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoFueraDeServicio, Nombre = "Fuera de Servicio" },
            new EstadoActivo { IdEstadoActivo = SeedIds.EstadoActivoDadoDeBaja, Nombre = "Dado de Baja" });

        modelBuilder.Entity<EstadoOrden>().HasData(
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenSolicitada, Nombre = EstadosOrden.Solicitada },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenDiagnosticada, Nombre = EstadosOrden.Diagnosticada },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenEnEjecucion, Nombre = EstadosOrden.EnEjecucion },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenCompletada, Nombre = EstadosOrden.Completada },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenAprobada, Nombre = EstadosOrden.Aprobada },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenEnEsperaDeRepuesto, Nombre = EstadosOrden.EnEsperaDeRepuesto },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenRechazada, Nombre = EstadosOrden.Rechazada },
            new EstadoOrden { IdEstadoOrden = SeedIds.EstadoOrdenCancelada, Nombre = EstadosOrden.Cancelada });

        modelBuilder.Entity<Rol>().HasData(
            new Rol { IdRol = SeedIds.RolAdministrador, Nombre = "Administrador", Descripcion = "Gestiona la flota vehicular, los catálogos, los usuarios y las órdenes de mantenimiento." },
            new Rol { IdRol = SeedIds.RolCoordinadorTecnico, Nombre = "Coordinador/Técnico", Descripcion = "Diagnostica órdenes, asigna técnicos y gestiona mantenimientos." },
            new Rol { IdRol = SeedIds.RolSolicitanteConsulta, Nombre = "Solicitante/Consulta", Descripcion = "Registra solicitudes y consulta sus órdenes." });
    }

    private static void FillCategorias(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaActivo>().HasData(
            Categoria(1, "Automóviles", "Vehículos livianos para traslados administrativos y supervisión.", 10000m, 1000m),
            Categoria(2, "Pickups", "Vehículos de trabajo para personal, herramientas y carga liviana.", 8000m, 800m),
            Categoria(3, "Microbuses", "Unidades para transporte colectivo de personal.", 7500m, 750m),
            Categoria(4, "Autobuses", "Unidades de alta capacidad para transporte regular de pasajeros.", 6000m, 600m),
            Categoria(5, "Camiones Livianos", "Vehículos de carga para distribución urbana y regional.", 7000m, 700m),
            Categoria(6, "Camiones Pesados", "Unidades de carga pesada con mantenimiento reforzado.", 5000m, 500m),
            Categoria(7, "Motocicletas", "Vehículos de dos ruedas para mensajería y operación.", 4000m, 400m));
    }

    private static CategoriaActivo Categoria(int id, string nombre, string descripcion, decimal intervalo, decimal margen) =>
        new()
        {
            IdCategoriaActivo = id,
            Nombre = nombre,
            Descripcion = descripcion,
            IntervaloMantenimientoKilometros = intervalo,
            MargenAvisoKilometros = margen
        };

    private static void FillEspecialidades(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { IdEspecialidad = 1, Nombre = "Mecánica Automotriz", Descripcion = "Motor, transmisión, suspensión y dirección." },
            new Especialidad { IdEspecialidad = 2, Nombre = "Electricidad y Electrónica Automotriz", Descripcion = "Batería, alternador, arranque, sensores y diagnóstico electrónico." },
            new Especialidad { IdEspecialidad = 3, Nombre = "Frenos y Suspensión", Descripcion = "Frenos, amortiguadores, dirección y tren delantero." },
            new Especialidad { IdEspecialidad = 4, Nombre = "Motores Diésel", Descripcion = "Inyección, turbo, combustible y emisiones de motores diésel." },
            new Especialidad { IdEspecialidad = 5, Nombre = "Llantas y Alineación", Descripcion = "Montaje, balanceo, alineación, rotación y desgaste de neumáticos." },
            new Especialidad { IdEspecialidad = 6, Nombre = "Aire Acondicionado Vehicular", Descripcion = "Diagnóstico y reparación de climatización vehicular." });
    }

    private static void FillTiposMantenimiento(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoMantenimiento>().HasData(
            Tipo(1, 1, "Servicio Preventivo General", "Cambio de aceite y filtros e inspección general por kilometraje.", "Preventivo"),
            Tipo(2, 3, "Revisión del Sistema de Frenos", "Inspección de pastillas, discos, tambores, líquido y líneas.", "Preventivo"),
            Tipo(3, 5, "Alineación, Balanceo y Rotación", "Alineación, balanceo y rotación programada de llantas.", "Preventivo"),
            Tipo(4, 2, "Diagnóstico Eléctrico", "Diagnóstico de batería, alternador, arranque, luces y sensores.", "Correctivo"),
            Tipo(5, 1, "Reparación de Motor", "Diagnóstico y reparación de fallas mecánicas del motor.", "Correctivo"),
            Tipo(6, 4, "Servicio de Inyección Diésel", "Limpieza y calibración de inyectores y sistema de combustible.", "Preventivo"),
            Tipo(7, 6, "Servicio de Aire Acondicionado", "Prueba de presión, detección de fugas y recarga de refrigerante.", "Preventivo"),
            Tipo(8, 3, "Reparación de Suspensión", "Sustitución de amortiguadores, bujes, rótulas y dirección.", "Correctivo"),
            Tipo(9, 5, "Sustitución de Llantas", "Reemplazo de neumáticos por desgaste, daño o vencimiento.", "Correctivo"),
            Tipo(10, 1, "Inspección Técnica de Seguridad", "Revisión integral de luces, frenos, dirección, fluidos y seguridad.", "Preventivo"),
            Tipo(11, 1, "Atención de Emergencia", "Atención inmediata de fallas que comprometen la seguridad o la operación del vehículo.", "Emergencia"));
    }

    private static TipoMantenimiento Tipo(int id, int especialidad, string nombre, string descripcion, string modalidad) =>
        new()
        {
            IdTipoMantenimiento = id,
            IdEspecialidadRequerida = especialidad,
            Nombre = nombre,
            Descripcion = descripcion,
            Modalidad = modalidad
        };
}
