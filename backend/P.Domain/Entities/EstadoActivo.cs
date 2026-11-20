namespace P.Domain.Entities;

public record class EstadoActivo
{
    public int IdEstadoActivo { get; set; }
    public string Nombre { get; set; } = null!;

    public virtual ICollection<Activo> Activos { get; set; } = new List<Activo>();
    public virtual ICollection<HistorialEstadoActivo> HistorialesComoEstadoAnterior { get; set; } = new List<HistorialEstadoActivo>();
    public virtual ICollection<HistorialEstadoActivo> HistorialesComoEstadoNuevo { get; set; } = new List<HistorialEstadoActivo>();
}

