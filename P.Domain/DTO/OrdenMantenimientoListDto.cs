namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas. Las relaciones se cargan con Include
/// en el repositorio (Activo, TipoMantenimiento, EstadoOrden, UsuarioSolicitante)
/// y Mapster aplana sus nombres.
/// </summary>
public record class OrdenMantenimientoListDto
{
    public int IdOrdenMantenimiento { get; set; }
    public string? Codigo { get; set; }
    public string? Motivo { get; set; }
    public string? Prioridad { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal CostoTotal { get; set; }

    // FKs que se mantienen para relacionar con las otras tablas + nombres para mostrar.
    public int IdActivo { get; set; }
    public string? CodigoActivo { get; set; }
    public string? NombreActivo { get; set; }
    public int IdTipoMantenimiento { get; set; }
    public string? NombreTipoMantenimiento { get; set; }
    public int IdEstadoOrden { get; set; }
    public string? NombreEstadoOrden { get; set; }
    public int IdUsuarioSolicitante { get; set; }
    public string? NombreUsuarioSolicitante { get; set; }
}
