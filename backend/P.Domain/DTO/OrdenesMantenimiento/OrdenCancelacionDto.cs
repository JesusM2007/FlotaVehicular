using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenCancelacionDto
{
    [StringLength(1000, ErrorMessage = "La observación no puede superar 1000 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string? Observacion { get; set; }
}
