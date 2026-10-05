namespace P.Domain.DTO;

public record class DetalleRepuestoOrdenDto
{
    public int IdDetalleRepuestoOrden { set; get; }
    public int IdRepuestosUtilizados { set; get; }
    public int IdRepuesto { set; get; }
    public decimal Cantidad { set; get; }
    public decimal CostoUnitarioAplicado { set; get; }
    public DateTime FechaUso { set; get; }
    public decimal Subtotal { set; get; }
}
