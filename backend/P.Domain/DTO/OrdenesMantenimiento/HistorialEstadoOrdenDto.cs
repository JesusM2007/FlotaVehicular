namespace P.Domain.DTO;

public record class HistorialEstadoOrdenDto
{
    public int IdHistorialEstadoOrden { get; set; }
    public int IdOrdenMantenimiento { get; set; }
    public string CodigoOrden { get; set; } = null!;
    public string EstadoAnterior { get; set; } = null!;
    public string EstadoNuevo { get; set; } = null!;
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = null!;
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }
}
