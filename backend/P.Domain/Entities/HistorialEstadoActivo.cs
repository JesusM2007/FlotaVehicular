namespace P.Domain.Entities;

public record class HistorialEstadoActivo
{
    public int IdHistorialEstadoActivo { get; set; }
    public int IdActivo { get; set; }
    public int IdEstadoAnterior { get; set; }
    public int IdEstadoNuevo { get; set; }
    public int IdUsuario { get; set; }
    public int? IdOrdenMantenimiento { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }

    public virtual Activo Activo { get; set; } = null!;
    public virtual EstadoActivo EstadoAnterior { get; set; } = null!;
    public virtual EstadoActivo EstadoNuevo { get; set; } = null!;
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual OrdenMantenimiento? OrdenMantenimiento { get; set; }
}

