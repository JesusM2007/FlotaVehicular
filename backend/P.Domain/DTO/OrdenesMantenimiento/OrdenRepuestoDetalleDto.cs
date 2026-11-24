namespace P.Domain.DTO;

public record class OrdenRepuestoDetalleDto
{
    public int IdRepuesto { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? UnidadMedida { get; set; }
    public decimal Cantidad { get; set; }
    public decimal StockDisponible { get; set; }
    public decimal? CostoUnitarioAplicado { get; set; }
    public decimal Subtotal { get; set; }
    public string Estado { get; set; } = null!;
}
