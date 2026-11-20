namespace P.Domain.Entities;

public record class Repuesto
{
    public int IdRepuesto { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string UnidadMedida { get; set; } = null!;
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }

    public virtual ICollection<RepuestoProveedor> RepuestoProveedores { get; set; } = new List<RepuestoProveedor>();
    public virtual ICollection<DetalleRepuestoOrden> DetallesRepuestoOrden { get; set; } = new List<DetalleRepuestoOrden>();
    public virtual ICollection<RepuestoPendienteOrden> RepuestosPendientesOrden { get; set; } = new List<RepuestoPendienteOrden>();
}

