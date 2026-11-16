using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class TecnicoEspecialidadCreateDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser un identificador positivo.")]
    public int IdEspecialidad { get; set; }

    [Required(ErrorMessage = "El nivel de certificación es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nivel debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string NivelCertificacion { get; set; } = "";

    [Required(ErrorMessage = "La fecha de obtención es obligatoria.")]
    public DateTime? FechaObtencion { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaObtencion.HasValue && (FechaObtencion.Value.Date > DateTime.Today || FechaObtencion.Value == DateTime.MinValue))
            yield return new ValidationResult("La fecha de obtención debe ser válida y no puede ser futura.", [nameof(FechaObtencion)]);
    }
}
