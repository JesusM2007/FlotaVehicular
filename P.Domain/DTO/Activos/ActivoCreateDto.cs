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
public record class ActivoCreateDto
{
    /// <summary>Código único del activo, por ejemplo «EXC-001».</summary>
    /// <example>EXC-001</example>
    [Required(ErrorMessage = "El código del activo es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 50 caracteres.")]
    [RegularExpression("^[A-Z]{2,5}(?:-[0-9]{2})?-[0-9]{3,6}$", ErrorMessage = "El código debe tener formato ABC-001 o ABC-02-001.")]
    public string Codigo { get; set; } = "";

    /// <summary>Nombre identificable de la máquina o equipo.</summary>
    /// <example>Excavadora hidráulica</example>
    [Required(ErrorMessage = "El nombre del activo es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = "";

    /// <summary>Descripción breve para identificar el uso o configuración del activo.</summary>
    /// <example>Equipo para movimiento de tierra en planta norte.</example>
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
    public string Descripcion { get; set; } = "";

    /// <summary>Identificador de la categoría del activo.</summary>
    /// <example>2</example>
    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria y debe existir.")]
    public int IdCategoriaActivo { get; set; }

    /// <summary>Fecha en que la organización adquirió el activo.</summary>
    /// <example>2022-06-15</example>
    [Required(ErrorMessage = "La fecha de adquisición es obligatoria.")]
    public DateTime? FechaAdquisicion { get; set; }

    /// <summary>Costo de referencia de adquisición en la moneda operativa.</summary>
    /// <example>185000.00</example>
    [Range(typeof(decimal), "0", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El costo de referencia no puede ser negativo.")]
    public decimal CostoReferencia { get; set; }

    /// <summary>Marca del fabricante.</summary>
    /// <example>Caterpillar</example>
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(80, ErrorMessage = "La marca no puede superar 80 caracteres.")]
    public string Marca { get; set; } = "";

    /// <summary>Modelo comercial del fabricante.</summary>
    /// <example>320D3</example>
    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(80, ErrorMessage = "El modelo no puede superar 80 caracteres.")]
    public string Modelo { get; set; } = "";

    /// <summary>Número de serie único grabado por el fabricante.</summary>
    /// <example>CAT0320D3AB12345</example>
    [Required(ErrorMessage = "El número de serie es obligatorio.")]
    [StringLength(100, ErrorMessage = "El número de serie no puede superar 100 caracteres.")]
    public string NumeroSerie { get; set; } = "";

    /// <summary>Ubicación física habitual del activo.</summary>
    /// <example>Planta norte - Patio de áridos</example>
    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(200, ErrorMessage = "La ubicación no puede superar 200 caracteres.")]
    public string Ubicacion { get; set; } = "";

    /// <summary>Nivel de criticidad operativa del activo.</summary>
    /// <example>Alta</example>
    [Required(ErrorMessage = "Debe indicar la criticidad.")]
    [RegularExpression("^(Baja|Media|Alta|Critica)$", ErrorMessage = "La criticidad debe ser una de: Baja, Media, Alta o Critica.")]
    public string Criticidad { get; set; } = "";

    /// <summary>Horas acumuladas al último mantenimiento preventivo.</summary>
    /// <example>1240.5</example>
    [Range(typeof(decimal), "0", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "Las horas de uso del último preventivo no pueden ser negativas.")]
    public decimal HorasUsoUltimoPreventivo { get; set; }

    /// <summary>Intervalo entre mantenimientos preventivos, expresado en horas.</summary>
    /// <example>500</example>
    [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El intervalo de mantenimiento debe ser mayor que cero.")]
    public decimal IntervaloMantenimientoHoras { get; set; }
}
