namespace P.Domain.Entities;

public record class RepuestoProveedor
{
    // Clave primaria compuesta: IdRepuesto, IdProveedor (configurar en el DbContext).
    public int IdRepuesto { get; set; }
    public int IdProveedor { get; set; }
    public decimal PrecioOfrecido { get; set; }
    public int TiempoEntregaDias { get; set; }
    public string Descripcion { get; set; } = null!;

    public virtual Repuesto Repuesto { get; set; } = null!;
    public virtual Proveedor Proveedor { get; set; } = null!;
}

