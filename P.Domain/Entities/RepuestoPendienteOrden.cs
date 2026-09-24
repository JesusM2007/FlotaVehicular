namespace P.Domain.Entities;

public record class RepuestoPendienteOrden
{
    public int IdRepuestoPendienteOrden { get; set; }
    public int IdOrdenMantenimiento { get; set; }
    public int IdRepuesto { get; set; }
    public decimal CantidadPendiente { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public string Estado { get; set; } = null!;

    public virtual OrdenMantenimiento OrdenMantenimiento { get; set; } = null!;
    public virtual Repuesto Repuesto { get; set; } = null!;
}

