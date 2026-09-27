namespace P.Domain.Entities;

public record class RepuestosUtilizados
{
    public int IdRepuestosUtilizados { get; set; }
    public int IdOrdenMantenimiento { get; set; }
    public DateTime FechaRegistro { get; set; }
    public decimal CostoTotal { get; set; }

    public virtual OrdenMantenimiento OrdenMantenimiento { get; set; } = null!;
    public virtual ICollection<DetalleRepuestoOrden> DetallesRepuestoOrden { get; set; } = new List<DetalleRepuestoOrden>();
}
