namespace P.Domain.DTO;

public record class CategoriaActivoDto
{
    public int IdCategoriaActivo { set; get; }
    public string? Nombre { set; get; }
    public string? Descripcion { set; get; }
    public decimal IntervaloMantenimientoHoras { set; get; }
    public decimal MargenAvisoHoras { set; get; }
}
