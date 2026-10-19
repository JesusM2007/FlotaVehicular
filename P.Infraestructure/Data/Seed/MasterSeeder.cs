using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// SEED MAESTRO EN TIEMPO DE EJECUCIÓN (UseSeeding).
/// Datos indispensables en TODOS los ambientes que requieren lógica.
/// Aquí vive el usuario administrador, porque OrdenMantenimiento.IdUsuarioSolicitante
/// es obligatorio: sin un usuario previo no se puede crear ni una sola orden.
/// </summary>
public static class MasterSeeder
{
    private const string AdminLogin = "admin";

    // Versión síncrona: la usan las herramientas de EF (dotnet ef database update).
    public static void Seed(DbContext context, string? adminPassword)
    {
        // Idempotencia: si el administrador ya existe, no se hace nada.
        if (context.Set<Usuario>().Any(u => u.Login == AdminLogin))
            return;

        context.Set<Usuario>().Add(CreateAdmin(adminPassword));
        context.SaveChanges();
    }

    // Versión asíncrona: la usa la aplicación (Database.MigrateAsync en Program.cs).
    public static async Task SeedAsync(DbContext context, string? adminPassword, CancellationToken cancellationToken)
    {
        if (await context.Set<Usuario>().AnyAsync(u => u.Login == AdminLogin, cancellationToken))
            return;

        context.Set<Usuario>().Add(CreateAdmin(adminPassword));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static Usuario CreateAdmin(string? adminPassword)
    {
        if (string.IsNullOrWhiteSpace(adminPassword))
            throw new InvalidOperationException("Configura Seed:AdminPassword en User Secrets (Development) o en una variable de entorno antes de crear el administrador inicial.");

        var admin = new Usuario
        {
            // IdUsuario es ValueGeneratedNever: se asigna explícitamente.
            IdUsuario = 1,
            IdRol = SeedIds.RolAdministrador,
            NombreCompleto = "Administrador del Sistema",
            Login = AdminLogin,
            Activo = true,
            FechaCreacion = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Unspecified)
        };

        // Nunca texto plano: se guarda el hash (PBKDF2 con salt aleatorio).
        admin.PasswordHash = new PasswordHasher<Usuario>().HashPassword(admin, adminPassword);
        return admin;
    }
}
