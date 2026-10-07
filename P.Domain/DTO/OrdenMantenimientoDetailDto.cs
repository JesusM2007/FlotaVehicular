namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE (una sola orden). Mantiene todos los campos escalares de la entidad,
/// agrega los nombres de las relaciones aplanadas y anida las colecciones:
/// técnicos asignados, repuestos utilizados e historial de estados.
/// Se llena con Include/ThenInclude + Mapster.
/// </summary>
public record class OrdenMantenimientoDetailDto
{
    public int IdOrdenMantenimiento { get; set; }
    public string? Codigo { get; set; }
    public string? Motivo { get; set; }
    public string? Diagnostico { get; set; }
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

    // Colecciones anidadas (la tabla intermedia OrdenTecnico no se expone).
    public List<TecnicoAsignadoDto> Tecnicos { get; set; } = new();
    public List<RepuestoUtilizadoDto> Repuestos { get; set; } = new();
    public List<EstadoOrdenCambioDto> Historial { get; set; } = new();
}
