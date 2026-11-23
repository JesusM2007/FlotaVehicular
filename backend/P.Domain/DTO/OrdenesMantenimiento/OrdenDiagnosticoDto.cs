using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenDiagnosticoDto
{
    [Required(ErrorMessage = "Debe indicar el diagnóstico.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "El diagnóstico debe tener entre 10 y 2000 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Diagnostico { get; set; } = "";

    [Required(ErrorMessage = "Debe indicar la prioridad diagnosticada.")]
    [RegularExpression("^(Baja|Media|Alta|Critica)$", ErrorMessage = "La prioridad debe ser una de: Baja, Media, Alta o Critica.")]
    public string Prioridad { get; set; } = "";
}
