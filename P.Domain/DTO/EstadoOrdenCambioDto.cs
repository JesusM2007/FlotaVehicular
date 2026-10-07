namespace P.Domain.DTO;

/// <summary>
/// Sub-DTO anidado en OrdenMantenimientoDetailDto: cambio de estado de la orden.
/// Aplana los nombres del estado anterior y del estado nuevo.
/// </summary>
public record class EstadoOrdenCambioDto
{
    public int IdHistorialEstadoOrden { get; set; }
    public string? NombreEstadoAnterior { get; set; }
    public string? NombreEstadoNuevo { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }
}
