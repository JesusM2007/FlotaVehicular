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

    // ---- EstadoOrden (IDs existentes 1..4 se conservan para no romper FKs) ----
    public const int EstadoOrdenSolicitada = 1;
    public const int EstadoOrdenDiagnosticada = 2;
    public const int EstadoOrdenEnEjecucion = 3;
    public const int EstadoOrdenCompletada = 4;
    public const int EstadoOrdenAprobada = 5;
    public const int EstadoOrdenEnEsperaDeRepuesto = 6;
    public const int EstadoOrdenRechazada = 7;
    public const int EstadoOrdenCancelada = 8;

    // ---- Rol ----
    public const int RolAdministrador = 1;
    public const int RolCoordinadorTecnico = 2;
    public const int RolSolicitanteConsulta = 3;

    // ---- Catalogos de clasificacion (1..N) ----
    public const int CategoriaDesde = 1;
    public const int EspecialidadDesde = 1;
    public const int TipoMantenimientoDesde = 1;
}
