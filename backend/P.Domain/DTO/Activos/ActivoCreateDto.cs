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
    /// <summary>Código interno único del vehículo, por ejemplo «VEH-001».</summary>
    /// <example>VEH-001</example>
    [Required(ErrorMessage = "El código del activo es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 50 caracteres.")]
    [RegularExpression("^[A-Z]{2,5}(?:-[0-9]{2})?-[0-9]{3,6}$", ErrorMessage = "El código debe tener formato ABC-001 o ABC-02-001.")]
    public string Codigo { get; set; } = "";

    /// <summary>Nombre identificable de la unidad.</summary>
    /// <example>Pickup de operaciones 01</example>
    [Required(ErrorMessage = "El nombre del activo es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Nombre { get; set; } = "";

    /// <summary>Descripción breve para identificar el uso o configuración del activo.</summary>
    /// <example>Vehículo asignado a supervisión de rutas regionales.</example>
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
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
    /// <example>Toyota</example>
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(80, ErrorMessage = "La marca no puede superar 80 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Marca { get; set; } = "";

    /// <summary>Modelo comercial del fabricante.</summary>
    /// <example>Hilux</example>
    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(80, ErrorMessage = "El modelo no puede superar 80 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Modelo { get; set; } = "";

    /// <summary>Placa única del vehículo.</summary>
    /// <example>ABC-123</example>
    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(20, ErrorMessage = "La placa no puede superar 20 caracteres.")]
    [RegularExpression("^[A-Z0-9-]{3,20}$", ErrorMessage = "La placa solo puede contener letras mayúsculas, números y guiones.")]
    public string Placa { get; set; } = "";

    /// <summary>VIN o número de chasis único del vehículo.</summary>
    /// <example>8AJHA3CD4M1234567</example>
    [Required(ErrorMessage = "El VIN es obligatorio.")]
    [StringLength(17, MinimumLength = 11, ErrorMessage = "El VIN debe tener entre 11 y 17 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Vin { get; set; } = "";

    /// <summary>Año modelo del vehículo.</summary>
    /// <example>2023</example>
    [Range(1950, 2100, ErrorMessage = "El año debe estar entre 1950 y 2100.")]
    public int Anio { get; set; }

    /// <summary>Tipo de combustible utilizado por el vehículo.</summary>
    /// <example>Diésel</example>
    [Required(ErrorMessage = "El tipo de combustible es obligatorio.")]
    [RegularExpression("^(Gasolina|Diésel|Híbrido|Eléctrico|GLP)$", ErrorMessage = "El combustible debe ser Gasolina, Diésel, Híbrido, Eléctrico o GLP.")]
    public string TipoCombustible { get; set; } = "";

    /// <summary>Ubicación física habitual del activo.</summary>
    /// <example>Plantel central - San José</example>
    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(200, ErrorMessage = "La ubicación no puede superar 200 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Ubicacion { get; set; } = "";

    /// <summary>Nivel de criticidad operativa del activo.</summary>
    /// <example>Alta</example>
    [Required(ErrorMessage = "Debe indicar la criticidad.")]
    [RegularExpression("^(Baja|Media|Alta|Critica)$", ErrorMessage = "La criticidad debe ser una de: Baja, Media, Alta o Critica.")]
    public string Criticidad { get; set; } = "";

    /// <summary>Kilometraje registrado al último mantenimiento preventivo.</summary>
    /// <example>45000</example>
    [Range(typeof(decimal), "0", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El kilometraje del último preventivo no puede ser negativo.")]
    public decimal KilometrajeUltimoPreventivo { get; set; }

    /// <summary>Intervalo entre mantenimientos preventivos, expresado en kilómetros.</summary>
    /// <example>10000</example>
    [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El intervalo de mantenimiento debe ser mayor que cero.")]
    public decimal IntervaloMantenimientoKilometros { get; set; }
}
