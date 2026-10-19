using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

/// <summary>
/// DTO de ENTRADA para registrar (POST) y actualizar (PUT) un activo.
///
/// No incluye estado, baja logica ni identificador:
///  - El estado inicial lo asigna el servidor ("Operativo") y la baja se hace por DELETE.
///  - Eliminado y FechaBaja nunca los define el cliente.
///  - La imagen se carga o reemplaza por el endpoint multipart; editar datos la conserva.
/// El codigo es unico en todo el catalogo; repetirlo responde 409.
/// </summary>
public record class ActivoGuardarDto
{
    [Required(ErrorMessage = "El código del activo es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 50 caracteres.")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "El nombre del activo es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
    public string Descripcion { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria y debe existir.")]
    public int IdCategoriaActivo { get; set; }

    [Required(ErrorMessage = "La fecha de adquisición es obligatoria.")]
    public DateTime? FechaAdquisicion { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El costo de referencia no puede ser negativo.")]
    public decimal CostoReferencia { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(80, ErrorMessage = "La marca no puede superar 80 caracteres.")]
    public string Marca { get; set; } = "";

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(80, ErrorMessage = "El modelo no puede superar 80 caracteres.")]
    public string Modelo { get; set; } = "";

    [Required(ErrorMessage = "El número de serie es obligatorio.")]
    [StringLength(100, ErrorMessage = "El número de serie no puede superar 100 caracteres.")]
    public string NumeroSerie { get; set; } = "";

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(200, ErrorMessage = "La ubicación no puede superar 200 caracteres.")]
    public string Ubicacion { get; set; } = "";

    [Required(ErrorMessage = "Debe indicar la criticidad.")]
    [RegularExpression("^(Baja|Media|Alta|Critica)$", ErrorMessage = "La criticidad debe ser una de: Baja, Media, Alta o Critica.")]
    public string Criticidad { get; set; } = "";

    [Range(typeof(decimal), "0", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "Las horas de uso del último preventivo no pueden ser negativas.")]
    public decimal HorasUsoUltimoPreventivo { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El intervalo de mantenimiento debe ser mayor que cero.")]
    public decimal IntervaloMantenimientoHoras { get; set; }
}
