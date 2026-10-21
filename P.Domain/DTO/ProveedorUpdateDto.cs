using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class ProveedorUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El contacto es obligatorio.")]
    [StringLength(150)]
    public string Contacto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20)]
    [Phone(ErrorMessage = "El teléfono no es válido.")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(100)]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(250)]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Las condiciones generales son obligatorias.")]
    [StringLength(1000)]
    public string CondicionesGenerales { get; set; } = "";
}
