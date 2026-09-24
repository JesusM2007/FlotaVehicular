namespace P.Domain.Entities;

public record class Proveedor
{
    public int IdProveedor { get; set; }
    public string Nombre { get; set; } = null!;
    public string Contacto { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string CondicionesGenerales { get; set; } = null!;

    public virtual ICollection<RepuestoProveedor> RepuestoProveedores { get; set; } = new List<RepuestoProveedor>();
}

