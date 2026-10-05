namespace P.Domain.DTO;

public record class RepuestoProveedorDto
{
    public int IdRepuesto { set; get; }
    public int IdProveedor { set; get; }
    public decimal PrecioOfrecido { set; get; }
    public int TiempoEntregaDias { set; get; }
    public string? Descripcion { set; get; }
}
