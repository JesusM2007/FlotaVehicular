namespace P.Domain.DTO;

public record class TecnicoEspecialidadDto
{
    public int IdTecnico { set; get; }
    public int IdEspecialidad { set; get; }
    public string? NivelCertificacion { set; get; }
    public DateTime FechaObtencion { set; get; }
}
