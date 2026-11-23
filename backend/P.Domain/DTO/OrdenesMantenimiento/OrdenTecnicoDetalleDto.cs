namespace P.Domain.DTO;

public record class OrdenTecnicoDetalleDto : OrdenTecnicoDto
{
    public string? NombreCompleto { get; set; }
    public int IdEspecialidad { get; set; }
    public string? NombreEspecialidad { get; set; }
    public decimal CostoManoObra { get; set; }
}
