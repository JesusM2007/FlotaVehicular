namespace P.Domain.DTO;

/// <summary>
/// Sub-DTO anidado en TecnicoDetailDto: especialidad del técnico con su nivel
/// de certificación.
/// </summary>
public record class EspecialidadTecnicoDto
{
    public int IdEspecialidad { get; set; }
    public string? NombreEspecialidad { get; set; }
    public string? NivelCertificacion { get; set; }
    public DateTime FechaObtencion { get; set; }
    public int AntiguedadAnios { get; set; }
}
