namespace P.Domain.DTO;

public record class CategoriaEnActivoDto
{
    public int IdCategoriaActivo { get; set; }
    public string? Nombre { get; set; }
    public decimal IntervaloMantenimientoHoras { get; set; }
    public decimal MargenAvisoHoras { get; set; }
}
