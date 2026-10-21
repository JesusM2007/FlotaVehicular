namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE (un solo repuesto). Mantiene los campos de la lista y anida sus
/// proveedores con el precio ofrecido y el tiempo de entrega. La tabla intermedia
/// RepuestoProveedor no se expone como tal: se llega con Include/ThenInclude.
/// </summary>
public record class RepuestoDetailDto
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

    // Proveedores anidados (la tabla intermedia RepuestoProveedor no se construye).
    public List<ProveedorRepuestoDto> Proveedores { get; set; } = new();
}
