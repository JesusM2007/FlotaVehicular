namespace P.Domain.DTO;

public record class RepuestoEnProveedorDto
{
    public int IdRepuesto { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public decimal PrecioOfrecido { get; set; }
    public int TiempoEntregaDias { get; set; }
    public string? Descripcion { get; set; }
}
