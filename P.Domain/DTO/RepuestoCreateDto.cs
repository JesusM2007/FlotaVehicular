using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class RepuestoCreateDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(50)]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500)]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(30)]
    public string UnidadMedida { get; set; } = "";

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El stock actual debe estar entre 0 y 9999999999999999.99.")]
    public decimal StockActual { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El stock mínimo debe estar entre 0 y 9999999999999999.99.")]
    public decimal StockMinimo { get; set; }
}
