namespace P.Domain.DTO;

/// <summary>
/// Sub-DTO anidado en OrdenMantenimientoDetailDto: técnico asignado a la orden.
/// Salta la tabla intermedia OrdenTecnico y conserva sus datos de trabajo.
/// </summary>
public record class TecnicoAsignadoDto
{
    public int IdTecnico { get; set; }
    public string? Identificacion { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Telefono { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public decimal HorasTrabajadas { get; set; }
    public decimal TarifaHoraAplicada { get; set; }
}
