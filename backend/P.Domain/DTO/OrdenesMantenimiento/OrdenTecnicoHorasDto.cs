using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenTecnicoHorasDto : IValidatableObject
{
    [Range(typeof(decimal), "0", "24", MinimumIsExclusive = true,
        ErrorMessage = "Las horas deben ser mayores que cero y no superar 24 por registro.")]
    public decimal Horas { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(Horas, 2) != Horas)
            yield return new ValidationResult("Las horas admiten como máximo dos decimales.", [nameof(Horas)]);
    }
}
