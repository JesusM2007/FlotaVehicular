namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas.
/// Las relaciones se cargan con Include en el repositorio (Activo, TipoMantenimiento,
/// EstadoOrden, UsuarioSolicitante) y Mapster aplana sus nombres.
/// Expone el codigo y el nombre del activo tambien en el listado (G8).
/// Mismo alcance Avance 1 que el detalle: sin costo total ni fecha de cierre.
/// </summary>
public record class OrdenMantenimientoListDto
{
    public int IdOrdenMantenimiento { get; set; }
    public string? Codigo { get; set; }
    public string? Motivo { get; set; }
    public string? Prioridad { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaProgramada { get; set; }

    // Activo relacionado (G8): codigo y nombre tambien en el listado.
    public int IdActivo { get; set; }
    public string? CodigoActivo { get; set; }
    public string? NombreActivo { get; set; }
    public string? EstadoActivo { get; set; }
    public string? CategoriaActivo { get; set; }

    public int IdTipoMantenimiento { get; set; }
    public string? NombreTipoMantenimiento { get; set; }
    public int IdEstadoOrden { get; set; }
    public string? NombreEstadoOrden { get; set; }
    public int IdUsuarioSolicitante { get; set; }
    public string? NombreUsuarioSolicitante { get; set; }

    // Campo calculado, no persistido (G7).
    public int DiasTranscurridos { get; set; }
    public int DiasEnEstadoActual { get; set; }
}
