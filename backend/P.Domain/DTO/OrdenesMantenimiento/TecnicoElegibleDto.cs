namespace P.Domain.DTO;

public record class TecnicoElegibleDto
{
    public int IdTecnico { get; set; }
    public string? NombreCompleto { get; set; }
    public int IdEspecialidad { get; set; }
    public string? NombreEspecialidad { get; set; }
    public string? NivelCertificacion { get; set; }
    public decimal TarifaHora { get; set; }
}
