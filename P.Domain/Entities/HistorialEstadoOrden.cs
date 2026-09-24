namespace P.Domain.Entities;

public record class HistorialEstadoOrden
{
    public int IdHistorialEstadoOrden { get; set; }
    public int IdOrdenMantenimiento { get; set; }
    public int IdEstadoAnterior { get; set; }
    public int IdEstadoNuevo { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }

    public virtual OrdenMantenimiento OrdenMantenimiento { get; set; } = null!;
    public virtual EstadoOrden EstadoAnterior { get; set; } = null!;
    public virtual EstadoOrden EstadoNuevo { get; set; } = null!;
    public virtual Usuario Usuario { get; set; } = null!;
}

