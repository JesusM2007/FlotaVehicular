namespace P.Domain.DTO;

public record class OrdenRepuestosResumenDto
{
    public int IdOrdenMantenimiento { get; set; }
    public IReadOnlyList<OrdenRepuestoDetalleDto> Consumidos { get; set; } = [];
    public IReadOnlyList<OrdenRepuestoDetalleDto> Pendientes { get; set; } = [];
    public decimal SubtotalRepuestos { get; set; }
}
