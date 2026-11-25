namespace P.Domain.DTO;

public record ReporteHistorialActivoDto
{
    public VehiculoHistorialDto Vehiculo { get; init; } = new();
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
    public ResumenHistorialActivoDto Resumen { get; init; } = new();
    public IReadOnlyList<EventoHistorialActivoDto> LineaTiempo { get; init; } = [];
}

public record VehiculoHistorialDto
{
    public int IdActivo { get; init; }
    public string Codigo { get; init; } = "";
    public string Nombre { get; init; } = "";
    public string Categoria { get; init; } = "";
    public string EstadoActual { get; init; } = "";
    public DateTime FechaAdquisicion { get; init; }
    // El modelo actual no almacena una fecha de registro fiable.
    public DateTime? FechaRegistro { get; init; }
}

public record ResumenHistorialActivoDto
{
    public int TotalOrdenes { get; init; }
    public int OrdenesCompletadas { get; init; }
    public IReadOnlyList<OrdenesPorTipoHistorialDto> OrdenesPorTipo { get; init; } = [];
}

public record OrdenesPorTipoHistorialDto
{
    public int IdTipoMantenimiento { get; init; }
    public string TipoMantenimiento { get; init; } = "";
    public int TotalOrdenes { get; init; }
    public int OrdenesCompletadas { get; init; }
}

public record EventoHistorialActivoDto
{
    public string TipoEvento { get; init; } = "";
    public DateTime FechaEvento { get; init; }
    public int IdActivo { get; init; }
    public int? IdHistorialEstadoActivo { get; init; }
    public int? IdOrdenMantenimiento { get; init; }
    public string? CodigoOrden { get; init; }
    public string? TipoMantenimiento { get; init; }
    public string? EstadoOrden { get; init; }
    public DateTime? FechaSolicitud { get; init; }
    public DateTime? FechaCierre { get; init; }
    public string? EstadoAnterior { get; init; }
    public string? EstadoNuevo { get; init; }
    public int? IdUsuario { get; init; }
    public string? Usuario { get; init; }
    public string? Observacion { get; init; }
}
