namespace P.Domain.Entities;

public record class EstadoOrden
{
    public int IdEstadoOrden { get; set; }
    public string Nombre { get; set; } = null!;

    public virtual ICollection<OrdenMantenimiento> OrdenesMantenimiento { get; set; } = new List<OrdenMantenimiento>();
    public virtual ICollection<HistorialEstadoOrden> HistorialesComoEstadoAnterior { get; set; } = new List<HistorialEstadoOrden>();
    public virtual ICollection<HistorialEstadoOrden> HistorialesComoEstadoNuevo { get; set; } = new List<HistorialEstadoOrden>();
}

