namespace P.Domain.DTO;

public record class CategoriaEnActivoDto
{
    public int IdCategoriaActivo { get; set; }
    public string? Nombre { get; set; }
    public decimal IntervaloMantenimientoKilometros { get; set; }
    public decimal MargenAvisoKilometros { get; set; }
}
