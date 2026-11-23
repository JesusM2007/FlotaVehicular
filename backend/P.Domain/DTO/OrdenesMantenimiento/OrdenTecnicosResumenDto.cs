namespace P.Domain.DTO;

public record class OrdenTecnicosResumenDto
{
    public int IdOrdenMantenimiento { get; set; }
    public IReadOnlyList<OrdenTecnicoDetalleDto> Tecnicos { get; set; } = [];
    public int CantidadTecnicos { get; set; }
    public decimal TotalHoras { get; set; }
    public decimal TotalManoObra { get; set; }
}
