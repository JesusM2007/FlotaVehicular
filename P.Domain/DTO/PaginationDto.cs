using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class PaginationDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "El número de página debe ser mayor que cero.")]
    public int PageNumber { get; set; }

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int PageSize { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((long)(PageNumber - 1) * PageSize > int.MaxValue)
            yield return new ValidationResult("La página solicitada supera el límite permitido.", [nameof(PageNumber)]);
    }
}
