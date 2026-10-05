namespace P.Domain.DTO;

public record class EspecialidadDto
{
    public int IdEspecialidad { set; get; }
    public string? Nombre { set; get; }
    public string? Descripcion { set; get; }
}
