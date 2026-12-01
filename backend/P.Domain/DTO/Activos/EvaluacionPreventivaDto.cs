using P.Domain.Entities;

namespace P.Domain.DTO;

public record EvaluacionPreventivaDto
{
    public int IdActivo { get; init; }
    public string Codigo { get; init; } = "";
    public string Nombre { get; init; } = "";
    public string Categoria { get; init; } = "";
    public string EstadoActivo { get; init; } = "";
    public string VariableControl { get; init; } = CategoriaActivo.VariableControlKilometraje;
    public string Unidad { get; init; } = "km";
    public decimal LecturaBase { get; init; }
    public decimal? LecturaActual { get; init; }
    public decimal? KilometrajeAcumulado { get; init; }
    public decimal IntervaloMantenimientoKilometros { get; init; }
    public decimal? PorcentajeConsumido { get; init; }
    public string EstadoPreventivo { get; init; } = "";
    public int? IdOrdenPreventivaAbierta { get; init; }
    public string? CodigoOrdenPreventivaAbierta { get; init; }
    public bool TieneOrdenPreventivaAbierta => CodigoOrdenPreventivaAbierta is not null;
}
