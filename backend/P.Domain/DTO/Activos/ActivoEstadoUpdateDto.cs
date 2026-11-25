using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class ActivoEstadoUpdateDto
{
    [Required(ErrorMessage = "El estado administrativo es obligatorio.")]
    [RegularExpression("^(Fuera de Servicio|Dado de Baja)$", ErrorMessage = "El estado debe ser Fuera de Servicio o Dado de Baja.")]
    public string Estado { get; set; } = "";

    [StringLength(1000, ErrorMessage = "La observación no puede superar 1000 caracteres.")]
    public string? Observacion { get; set; }
}
