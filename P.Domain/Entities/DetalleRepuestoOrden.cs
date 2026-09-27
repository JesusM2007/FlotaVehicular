namespace P.Domain.Entities;

public record class DetalleRepuestoOrden
{
    public int IdDetalleRepuestoOrden { get; set; }
    public int IdRepuestosUtilizados { get; set; }
    public int IdRepuesto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitarioAplicado { get; set; }
    public DateTime FechaUso { get; set; }

    public decimal Subtotal => Cantidad * CostoUnitarioAplicado;

    public virtual RepuestosUtilizados RepuestosUtilizados { get; set; } = null!;
    public virtual Repuesto Repuesto { get; set; } = null!;
}

