namespace P.Domain.DTO;

/// <summary>
/// Sub-DTO anidado en OrdenMantenimientoDetailDto: repuesto utilizado en la orden.
/// Recorre RepuestosUtilizados → DetalleRepuestoOrden → Repuesto.
/// </summary>
public record class RepuestoUtilizadoDto
{
    public int IdDetalleRepuestoOrden { get; set; }
    public int IdRepuesto { get; set; }
    public string? CodigoRepuesto { get; set; }
    public string? NombreRepuesto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitarioAplicado { get; set; }
    public DateTime FechaUso { get; set; }
    public decimal Subtotal { get; set; }
}
