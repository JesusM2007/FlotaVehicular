namespace P.Domain.DTO;

public record class OrdenTecnicoDto
{
    public int IdOrdenMantenimiento { get; set; }
    public int IdTecnico { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public decimal HorasTrabajadas { get; set; }
    public decimal TarifaHoraAplicada { get; set; }
}
