namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE (un solo activo). Mantiene todos los campos escalares de la entidad
/// y agrega los nombres de la categoría y del estado aplanados.
/// Incluye la categoría, los campos calculados y el resumen de órdenes asociadas.
/// </summary>
public record class ActivoDetailDto
{
    public int IdActivo { get; set; }
    public int IdCategoriaActivo { get; set; }
    public int IdEstadoActivo { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public decimal CostoReferencia { get; set; }
    public string? ImagenUrl { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public string? Ubicacion { get; set; }
    public string? Criticidad { get; set; }
    public decimal HorasUsoUltimoPreventivo { get; set; }
    public decimal IntervaloMantenimientoHoras { get; set; }
    public int AntiguedadAnios { get; set; }
    public int CantidadOrdenes { get; set; }
    public CategoriaEnActivoDto Categoria { get; set; } = new();
    public List<OrdenEnActivoDto> Ordenes { get; set; } = new();

    // Nombres aplanados de las relaciones.
    public string? NombreCategoria { get; set; }
    public string? NombreEstado { get; set; }
}
