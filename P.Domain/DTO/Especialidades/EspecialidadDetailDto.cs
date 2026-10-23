namespace P.Domain.DTO;

public record class EspecialidadDetailDto
{
    public int IdEspecialidad { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public List<TecnicoEnEspecialidadDto> Tecnicos { get; set; } = new();
}
