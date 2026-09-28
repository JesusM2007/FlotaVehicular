using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// Seed maestro de catálogos estáticos vía HasData.
/// Reglas:
///  - Solo catálogos con IDs fijos que no cambian.
///  - Nunca datos dinámicos aquí (Admin, hashes, fechas) -> eso va en UseSeeding (MasterSeeder).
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
        
        // modelBuilder.Entity<EstadoActivo>().HasData(
        //     new EstadoActivo { IdEstadoActivo = 1, Nombre = "" },   
        // );

      
        // modelBuilder.Entity<EstadoOrden>().HasData(
        //     new EstadoOrden { IdEstadoOrden = 1, Nombre = "" },      
        // );

    
        // modelBuilder.Entity<Rol>().HasData(
        //     new Rol { IdRol = 1, Nombre = "", Descripcion = "" },  
        // );
    }

    /// <summary>
    /// CategoriaActivo: catálogo de clasificación de activos (IDs fijos).
    /// </summary>
    private static void FillTableCategoriaActivo(ModelBuilder modelBuilder)
    {
    
        // modelBuilder.Entity<CategoriaActivo>().HasData(
        //     new CategoriaActivo
        //     {
        //         IdCategoriaActivo = 1,              
        //         Nombre = "",
        //         Descripcion = "",
        //         IntervaloMantenimientoHoras = 0m,
        //         MargenAvisoHoras = 0m,
        //     },
        // );
    }

    /// <summary>
    /// Especialidad: debe sembrarse antes que TipoMantenimiento (FK IdEspecialidadRequerida).
    /// </summary>
    private static void FillTableEspecialidad(ModelBuilder modelBuilder)
    {
    
  
        // =============================================================
        // modelBuilder.Entity<Especialidad>().HasData(
        //     new Especialidad { IdEspecialidad = 1, Nombre = "", Descripcion = "" }, 
        // );
    }

    /// <summary>
    /// TipoMantenimiento: depende de Especialidad (IdEspecialidadRequerida).
    /// </summary>
    private static void FillTableTipoMantenimiento(ModelBuilder modelBuilder)
    {
       
        
        // modelBuilder.Entity<TipoMantenimiento>().HasData(
        //     new TipoMantenimiento
        //     {
        //         IdTipoMantenimiento = 1,             
        //         IdEspecialidadRequerida = 1,         //debe coincidir con Especialidad
        //         Nombre = "",
        //         Descripcion = "",
        //         Modalidad = "",
        //     },
        // );
    }
}
