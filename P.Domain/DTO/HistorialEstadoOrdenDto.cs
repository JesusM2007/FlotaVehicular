namespace P.Domain.DTO;

public record class HistorialEstadoOrdenDto
{
    public int IdHistorialEstadoOrden { set; get; }
    public int IdOrdenMantenimiento { set; get; }
    public int IdEstadoAnterior { set; get; }
    public int IdEstadoNuevo { set; get; }
    public int IdUsuario { set; get; }
    public DateTime FechaCambio { set; get; }
    public string? Observacion { set; get; }
}
