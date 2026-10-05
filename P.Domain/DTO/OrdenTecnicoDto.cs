namespace P.Domain.DTO;

public record class OrdenTecnicoDto
{
    public int IdOrdenMantenimiento { set; get; }
    public int IdTecnico { set; get; }
    public DateTime FechaAsignacion { set; get; }
    public decimal HorasTrabajadas { set; get; }
    public decimal TarifaHoraAplicada { set; get; }
}
