using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// SEED DE DESARROLLO (UseAsyncSeeding, solo si el ambiente es Development).
/// Datos operativos ficticios de flota vehicular: personal, vehículos,
/// técnicos, repuestos, proveedores y órdenes. Nunca llega a producción.
///
/// Los catalogos (estados, roles, categorias, especialidades y tipos de
/// mantenimiento) NO se siembran aqui: viajan dentro de la migracion via HasData.
/// Esta clase solo inserta lo que depende de esos catalogos.
/// </summary>
public static class DevelopmentSeeder
{
    public static void Seed(DbContext context, string? demoPassword) =>
        SeedAsync(context, demoPassword, CancellationToken.None).GetAwaiter().GetResult();

    public static async Task SeedAsync(DbContext context, string? demoPassword, CancellationToken ct)
    {
        // Idempotencia: Activo solo lo siembra esta clase, asi que es un buen centinela.
        // No se puede usar Usuario como centinela porque MasterSeeder ya creo el admin.
        if (await context.Set<Activo>().AnyAsync(ct))
            return;

        // Todo o nada: si Migrate dejo una transaccion abierta se participa en ella;
        // si no, se abre una propia. Asi nunca quedan datos a medias.
        await using var transaction = context.Database.CurrentTransaction is null
            ? await context.Database.BeginTransactionAsync(ct)
            : null;

        // 1. Entidades base (sus FK apuntan a catalogos con IDs estables)
        context.Set<Usuario>().AddRange(DemoData.Personal(demoPassword));
        await context.SaveChangesAsync(ct);

        context.Set<Activo>().AddRange(DemoData.Activos());
        context.Set<Tecnico>().AddRange(DemoData.Tecnicos());
        context.Set<Repuesto>().AddRange(DemoData.Repuestos());
        context.Set<Proveedor>().AddRange(DemoData.Proveedores());
        await context.SaveChangesAsync(ct);

        // 2. Tablas puente N:N con sus atributos propios
        //    (nivel de certificacion / precio y tiempo de entrega)
        context.Set<TecnicoEspecialidad>().AddRange(DemoData.TecnicoEspecialidades());
        context.Set<RepuestoProveedor>().AddRange(DemoData.RepuestoProveedores());
        await context.SaveChangesAsync(ct);

        // 3. Entidades operativas: ordenes de mantenimiento.
        //    Todas nacen en estado Solicitada y con el usuario solicitante ya sembrado.
        context.Set<OrdenMantenimiento>().AddRange(DemoData.Ordenes());
        await context.SaveChangesAsync(ct);

        if (transaction is not null)
            await transaction.CommitAsync(ct);
    }
}
