namespace P.Domain.DTO;

public record class RepuestoPendienteOrdenDto
{
    public int IdRepuestoPendienteOrden { set; get; }
    public int IdOrdenMantenimiento { set; get; }
    public int IdRepuesto { set; get; }
    public decimal CantidadPendiente { set; get; }
    public DateTime FechaSolicitud { set; get; }
    public string? Estado { set; get; }
}
