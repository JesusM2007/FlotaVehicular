using Microsoft.EntityFrameworkCore;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// Seed de datos dinámicos vía UseSeeding (nunca HasData).
/// Aquí va lo que no puede ir en migraciones: contraseñas con hash,
/// usuarios creados en tiempo de ejecución, valores calculados, etc.
/// Se invoca desde Program.cs al configurar el DbContext.
/// </summary>
public static class MasterSeeder
{
    /// <summary>
    /// Ejecutado por UseSeeding (síncrono). Idempotente: validar existencia antes de insertar.
    /// TODO: sembrar Usuario Admin (Rol de CatalogSeeder + PasswordHash generado).
    /// </summary>
    public static void Seed(DbContext context)
    {
        // Ejemplo 
        // if (!context.Set<Usuario>().Any(u => u.Login == "admin"))
        // {
        //     context.Set<Usuario>().Add(new Usuario { ... PasswordHash = <hash> ... });
        //     context.SaveChanges();
        // }
        _ = context;
    }

    /// <summary>
    /// Ejecutado por UseAsyncSeeding (contraparte asincrónica obligatoria de UseSeeding).
    /// TODO: mismo flujo que Seed pero con async/await y CancellationToken.
    /// </summary>
    public static Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        Seed(context);
        return Task.CompletedTask;
    }
}
