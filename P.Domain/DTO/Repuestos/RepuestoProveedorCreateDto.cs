using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

/// <summary>Condiciones comerciales de una pareja repuesto-proveedor.</summary>
public record class RepuestoProveedorCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El proveedor debe ser un identificador positivo.")]
    public int IdProveedor { get; set; }

    [Required(ErrorMessage = "El precio ofrecido es obligatorio.")]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El precio ofrecido no puede ser negativo ni exceder la precisión permitida.")]
    public decimal? PrecioOfrecido { get; set; }

    [Required(ErrorMessage = "El tiempo de entrega es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El tiempo de entrega no puede ser negativo.")]
    public int? TiempoEntregaDias { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string Descripcion { get; set; } = "";
}
