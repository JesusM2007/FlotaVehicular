namespace P.Domain.DTO;

public record class ActivoDto
{
    public int IdActivo { set; get; }
    public int IdCategoriaActivo { set; get; }
    public int IdEstadoActivo { set; get; }
    public string? Codigo { set; get; }
    public string? Nombre { set; get; }
    public string? Descripcion { set; get; }
    public DateTime FechaAdquisicion { set; get; }
    public decimal CostoReferencia { set; get; }
    public string? ImagenUrl { set; get; }
    public string? Marca { set; get; }
    public string? Modelo { set; get; }
    public string? NumeroSerie { set; get; }
    public string? Ubicacion { set; get; }
    public string? Criticidad { set; get; }
    public decimal HorasUsoUltimoPreventivo { set; get; }
    public decimal IntervaloMantenimientoHoras { set; get; }
}
