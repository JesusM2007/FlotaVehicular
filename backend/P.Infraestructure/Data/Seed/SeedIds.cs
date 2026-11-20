namespace P.Infraestructure.Data.Seed;

/// <summary>
/// IDs estables de los catálogos sembrados con HasData (CatalogSeeder).
/// Los seeders de tiempo de ejecución los usan en lugar de "números mágicos",
/// y si un día cambia el orden de un HasData solo se edita este archivo.
/// </summary>
public static class SeedIds
{
    // ---- EstadoActivo (C20: los cuatro estados mínimos) ----
    public const int EstadoActivoOperativo = 1;
    public const int EstadoActivoEnMantenimiento = 2;
    public const int EstadoActivoFueraDeServicio = 3;
    public const int EstadoActivoDadoDeBaja = 4;

    // ---- EstadoOrden (G10: "Solicitada" es el estado forzado al crear) ----
    public const int EstadoOrdenSolicitada = 1;

    // ---- Rol ----
    public const int RolAdministrador = 1;
    public const int RolCoordinadorTecnico = 2;
    public const int RolSolicitanteConsulta = 3;

    // ---- Catalogos de clasificacion (1..N) ----
    public const int CategoriaDesde = 1;
    public const int EspecialidadDesde = 1;
    public const int TipoMantenimientoDesde = 1;
}
