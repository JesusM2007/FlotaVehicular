namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas. StockStatus es un campo calculado que
/// resuelve el mapper: StockActual por debajo de StockMinimo → "StockBajo".
/// </summary>
public record class RepuestoListDto
{
    public int IdRepuesto { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string? UnidadMedida { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
    public string? StockStatus { get; set; }
    public decimal CantidadFaltante { get; set; }
    public int CantidadProveedores { get; set; }
}
