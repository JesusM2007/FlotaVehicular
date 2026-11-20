using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class RepuestoCreateDto
{
    [Required(ErrorMessage = "El código del repuesto es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 50 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(30, ErrorMessage = "La unidad de medida no puede superar 30 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string UnidadMedida { get; set; } = "";

    [Required(ErrorMessage = "El stock actual es obligatorio.")]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El stock actual no puede ser negativo ni exceder la precisión permitida.")]
    public decimal? StockActual { get; set; }

    [Required(ErrorMessage = "El stock mínimo es obligatorio.")]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El stock mínimo no puede ser negativo ni exceder la precisión permitida.")]
    public decimal? StockMinimo { get; set; }
}
