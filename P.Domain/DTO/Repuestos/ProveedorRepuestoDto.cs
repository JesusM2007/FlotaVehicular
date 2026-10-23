namespace P.Domain.DTO;

/// <summary>
/// Sub-DTO anidado en RepuestoDetailDto: proveedor del repuesto con las condiciones
/// comerciales de la tabla intermedia.
/// </summary>
public record class ProveedorRepuestoDto
{
    public int IdProveedor { get; set; }
    public string? NombreProveedor { get; set; }
    public decimal PrecioOfrecido { get; set; }
    public int TiempoEntregaDias { get; set; }
    public string? Descripcion { get; set; }
}
