namespace P.Domain.DTO;

public record class TecnicoEnEspecialidadDto
{
    public int IdTecnico { get; set; }
    public string? NombreCompleto { get; set; }
    public string? NivelCertificacion { get; set; }
    public bool Disponible { get; set; }
}
