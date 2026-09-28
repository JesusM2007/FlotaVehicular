using Microsoft.EntityFrameworkCore;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// Seed de datos demo SOLO para el entorno Development.
/// Se invoca junto a MasterSeeder desde UseSeeding/UseAsyncSeeding en Program.cs,
/// condicionado a builder.Environment.IsDevelopment().
/// Nunca mezclar con HasData.
/// </summary>
public static class DevelopmentSeeder
{
    /// <summary>
    /// TODO: datos demo (técnicos, activos, repuestos...) usando DemoData.
    /// Idempotente: validar existencia antes de insertar.
    /// </summary>
    public static void Seed(DbContext context)
    {
        _ = context;
    }

    /// <summary>
    /// Contraparte asincrónica para UseAsyncSeeding.
    /// </summary>
    public static Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        Seed(context);
        return Task.CompletedTask;
    }
}
