namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE (una sola orden).
///
/// Alcance Avance 1 (enunciado 5.5): solo los campos minimos del rubro G1,
/// las relaciones resueltas del rubro G6 y el campo calculado del rubro G7.
/// El detalle incorpora progresivamente los campos del Avance 2. Las acciones
/// disponibles se calculan con la máquina de estados y el rol autenticado.
/// </summary>
public record class OrdenMantenimientoDetailDto
{
    // Campos minimos de la orden (G1).
    public int IdOrdenMantenimiento { get; set; }
    public string? Codigo { get; set; }
    public string? Motivo { get; set; }
    public string? Prioridad { get; set; }
    public string? Diagnostico { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal SubtotalRepuestos { get; set; }
    public decimal CostoManoObra { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal TotalHoras { get; set; }
    public int CantidadTecnicos { get; set; }
    public IReadOnlyList<OrdenTecnicoDetalleDto> Tecnicos { get; set; } = [];
    public IReadOnlyList<OrdenRepuestoDetalleDto> RepuestosConsumidos { get; set; } = [];
    public IReadOnlyList<OrdenRepuestoDetalleDto> RepuestosPendientes { get; set; } = [];

    // Activo relacionado (G6): id, codigo, nombre, estado actual y categoria.
    public int IdActivo { get; set; }
    public string? CodigoActivo { get; set; }
    public string? NombreActivo { get; set; }
    public string? EstadoActivo { get; set; }
    public int IdCategoriaActivo { get; set; }
    public string? CategoriaActivo { get; set; }

    // Resto de relaciones resueltas.
    public int IdTipoMantenimiento { get; set; }
    public string? NombreTipoMantenimiento { get; set; }
    public int IdEstadoOrden { get; set; }
    public string? NombreEstadoOrden { get; set; }
    public int IdUsuarioSolicitante { get; set; }
    public string? NombreUsuarioSolicitante { get; set; }

    // Campo calculado, no persistido (G7).
    public int DiasTranscurridos { get; set; }
    public int DiasEnEstadoActual { get; set; }
    public IReadOnlyList<string> AccionesDisponibles { get; set; } = [];
}
