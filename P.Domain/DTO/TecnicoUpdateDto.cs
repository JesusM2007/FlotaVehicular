using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class TecnicoUpdateDto
{
    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [StringLength(30, MinimumLength = 2)]
    public string Identificacion { get; set; } = "";

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 2)]
    public string NombreCompleto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20)]
    [Phone(ErrorMessage = "El teléfono no es válido.")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(100)]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string Correo { get; set; } = "";

    public bool Disponible { get; set; } = true;

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "La tarifa debe estar entre 0 y 9999999999999999.99.")]
    public decimal TarifaHora { get; set; }
}
