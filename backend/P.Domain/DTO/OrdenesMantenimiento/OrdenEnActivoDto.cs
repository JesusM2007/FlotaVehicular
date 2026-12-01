namespace P.Domain.DTO;

public record class OrdenEnActivoDto
{
    public int IdOrdenMantenimiento { get; set; }
    public string? Codigo { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public string? TipoMantenimiento { get; set; }
    public string? Prioridad { get; set; }
    public string? Estado { get; set; }
}
