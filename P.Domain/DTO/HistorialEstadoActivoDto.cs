namespace P.Domain.DTO;

public record class HistorialEstadoActivoDto
{
    public int IdHistorialEstadoActivo { set; get; }
    public int IdActivo { set; get; }
    public int IdEstadoAnterior { set; get; }
    public int IdEstadoNuevo { set; get; }
    public int IdUsuario { set; get; }
    public DateTime FechaCambio { set; get; }
    public string? Observacion { set; get; }
}
