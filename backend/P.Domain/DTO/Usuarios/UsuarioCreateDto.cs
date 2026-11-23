using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class UsuarioCreateDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre completo debe tener entre 2 y 150 caracteres.")]
    [RegularExpression(@"^[^<>\p{Cc}]*$", ErrorMessage = "El nombre no admite caracteres de control, < ni >.")]
    public string NombreCompleto { get; set; } = "";

    [Required(ErrorMessage = "El login es obligatorio.")]
    [StringLength(50, ErrorMessage = "El login no puede superar 50 caracteres.")]
    [RegularExpression(@"^[\p{L}\p{N}._-]+$", ErrorMessage = "El login solo admite letras, números, punto, guion y guion bajo.")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, ErrorMessage = "La contraseña no puede superar 100 caracteres.")]
    public string Password { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un rol válido.")]
    public int IdRol { get; set; }
}
