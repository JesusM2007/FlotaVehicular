namespace P.Domain.DTO;

public record class TipoMantenimientoDto
{
    public int IdTipoMantenimiento { set; get; }
    public int IdEspecialidadRequerida { set; get; }
    public string? Nombre { set; get; }
    public string? Descripcion { set; get; }
    public string? Modalidad { set; get; }
}
