namespace P.Domain.DTO;

public record class ProveedorListDto
{
    public int IdProveedor { set; get; }
    public string? Nombre { set; get; }
    public string? Contacto { set; get; }
    public string? Telefono { set; get; }
    public string? Correo { set; get; }
    public string? Direccion { set; get; }
    public string? CondicionesGenerales { set; get; }
}
