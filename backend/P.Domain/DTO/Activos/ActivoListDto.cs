namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas. Las relaciones se cargan con Include
/// en el repositorio (CategoriaActivo, EstadoActivo) y Mapster aplana sus nombres.
/// MargenAvisoKilometros viene de la categoría: pieza para la regla de negocio de
/// EstadoMantenimiento, que se definirá según los estados del activo.
/// </summary>
public record class ActivoListDto
{
    public int IdActivo { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? Placa { get; set; }
    public int Anio { get; set; }
    public string? TipoCombustible { get; set; }
    public string? Ubicacion { get; set; }
    public string? Criticidad { get; set; }
    public decimal CostoReferencia { get; set; }
    public decimal KilometrajeUltimoPreventivo { get; set; }
    public decimal IntervaloMantenimientoKilometros { get; set; }
    public decimal? LecturaActual { get; set; }
    public decimal? KilometrajeAcumulado { get; set; }
    public decimal? PorcentajeConsumido { get; set; }
    public string EstadoPreventivo { get; set; } = "";
    public string? ImagenUrl { get; set; }
    public int AntiguedadAnios { get; set; }
    public int CantidadOrdenes { get; set; }

    // FKs que se mantienen para relacionar con las otras tablas + nombres para mostrar.
    public int IdCategoriaActivo { get; set; }
    public string? NombreCategoria { get; set; }
    public decimal MargenAvisoKilometros { get; set; }
    public int IdEstadoActivo { get; set; }
    public string? NombreEstado { get; set; }
}
