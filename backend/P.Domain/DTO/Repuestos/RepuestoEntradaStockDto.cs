using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class RepuestoEntradaStockDto : IValidatableObject
{
    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La cantidad debe ser positiva y no exceder el límite de stock.")]
    public decimal? Cantidad { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Cantidad.HasValue && decimal.Round(Cantidad.Value, 2) != Cantidad.Value)
            yield return new ValidationResult("La cantidad admite como máximo dos decimales.", [nameof(Cantidad)]);
    }
}
