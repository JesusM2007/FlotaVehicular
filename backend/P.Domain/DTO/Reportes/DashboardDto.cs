namespace P.Domain.DTO;

public record DashboardDto
{
    public DateOnly? FechaDesde { get; init; }
    public DateOnly? FechaHasta { get; init; }
    public int TotalOrdenes => OrdenesPorEstado.Sum(e => e.Cantidad);
    public IReadOnlyList<OrdenesPorEstadoDashboardDto> OrdenesPorEstado { get; init; } = [];
    public IReadOnlyList<AlertaPreventivaDashboardDto> AlertasPreventivo { get; init; } = [];
    public IReadOnlyList<AlertaStockDashboardDto> AlertasStockBajo { get; init; } = [];
}

public record OrdenesPorEstadoDashboardDto
{
    public int IdEstadoOrden { get; init; }
    public string Nombre { get; init; } = "";
    public int Cantidad { get; init; }
}

public record AlertaPreventivaDashboardDto
{
    public int IdActivo { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal? PorcentajeConsumido { get; set; }
    public string EstadoPreventivo { get; set; } = "";
}

public record AlertaStockDashboardDto
{
    public int IdRepuesto { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal CantidadFaltante { get; set; }
    public ProveedorRecomendadoDashboardDto? ProveedorRecomendado { get; set; }
}

public record ProveedorRecomendadoDashboardDto
{
    public int IdProveedor { get; set; }
    public string? NombreProveedor { get; set; }
}
