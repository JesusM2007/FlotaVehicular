using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class TecnicoCreateDto
{
    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "La identificación debe tener entre 2 y 30 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Identificacion { get; set; } = "";

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string NombreCompleto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El correo no puede superar 100 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Correo { get; set; } = "";

    public bool Disponible { get; set; } = true;

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La tarifa por hora no puede ser negativa ni exceder la precisión permitida.")]
    public decimal TarifaHora { get; set; }

    public bool Activo { get; set; } = true;
}
