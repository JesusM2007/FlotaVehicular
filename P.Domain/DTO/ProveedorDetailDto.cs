namespace P.Domain.DTO;

public record class ProveedorDetailDto
{
    public int IdProveedor { get; set; }
    public string? Nombre { get; set; }
    public string? Contacto { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public string? CondicionesGenerales { get; set; }
    public List<RepuestoEnProveedorDto> Repuestos { get; set; } = new();
}
