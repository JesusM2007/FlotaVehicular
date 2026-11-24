namespace P.Domain.DTO;

public record class HistorialEstadoActivoDto
{
    public int IdHistorialEstadoActivo { get; set; }
    public int IdActivo { get; set; }
    public string CodigoActivo { get; set; } = null!;
    public string NombreActivo { get; set; } = null!;
    public string EstadoAnterior { get; set; } = null!;
    public string EstadoNuevo { get; set; } = null!;
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = null!;
    public int? IdOrdenMantenimiento { get; set; }
    public string? CodigoOrden { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }
}
