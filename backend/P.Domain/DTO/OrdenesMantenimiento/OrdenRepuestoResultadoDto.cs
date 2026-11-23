namespace P.Domain.DTO;

public record class OrdenRepuestoResultadoDto
{
    public int IdOrdenMantenimiento { get; set; }
    public int IdRepuesto { get; set; }
    public string? CodigoRepuesto { get; set; }
    public string? NombreRepuesto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal StockDisponible { get; set; }
    public decimal? CostoUnitarioAplicado { get; set; }
    public decimal Subtotal { get; set; }
    public string Estado { get; set; } = null!;
    public string NombreEstadoOrden { get; set; } = null!;
    public IReadOnlyList<string> AccionesDisponibles { get; set; } = [];
}
