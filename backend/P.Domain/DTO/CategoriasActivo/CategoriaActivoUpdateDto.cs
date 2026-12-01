using System.ComponentModel.DataAnnotations;

using P.Domain.Entities;

namespace P.Domain.DTO;

/// <summary>
/// DTO de ENTRADA para actualizar una categoría de activo.
/// El Id viene por la ruta, no en el cuerpo.
/// </summary>
public record class CategoriaActivoUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "Seleccione la variable de control.")]
    [RegularExpression(CategoriaActivo.VariableControlKilometraje, ErrorMessage = "La variable de control de la flota debe ser Kilometraje.")]
    public string VariableControl { get; set; } = CategoriaActivo.VariableControlKilometraje;

    [Range(1, 10000, ErrorMessage = "El intervalo de mantenimiento preventivo debe estar entre 1 y 10000 kilómetros.")]
    public decimal IntervaloMantenimientoKilometros { get; set; }

    [Range(0, 1000, ErrorMessage = "El margen de aviso debe estar entre 0 y 1000 kilómetros.")]
    public decimal MargenAvisoKilometros { get; set; }
}
