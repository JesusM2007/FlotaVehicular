using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class LecturaKilometrajeCreateDto : IValidatableObject
{
    [Required(ErrorMessage = "Debe indicar el kilometraje acumulado.")]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El kilometraje está fuera del rango permitido.")]
    public decimal? KilometrajeAcumulado { get; set; }

    public DateOnly? FechaLectura { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (KilometrajeAcumulado is decimal kilometraje && decimal.Round(kilometraje, 2) != kilometraje)
            yield return new ValidationResult("Ingrese como máximo dos decimales.", [nameof(KilometrajeAcumulado)]);

        if (FechaLectura > DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-6)))
            yield return new ValidationResult("La fecha de lectura no puede ser futura.", [nameof(FechaLectura)]);
    }
}
