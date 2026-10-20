using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class ProveedorGuardarDto
{
    [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El contacto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El contacto no puede superar 150 caracteres.")]
    public string Contacto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El correo no puede superar 100 caracteres.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(250, ErrorMessage = "La dirección no puede superar 250 caracteres.")]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Las condiciones generales son obligatorias.")]
    [StringLength(1000, ErrorMessage = "Las condiciones no pueden superar 1000 caracteres.")]
    public string CondicionesGenerales { get; set; } = "";
}
