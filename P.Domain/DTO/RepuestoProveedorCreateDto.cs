using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class RepuestoProveedorCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El proveedor es obligatorio.")]
    public int IdProveedor { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El precio ofrecido debe estar entre 0 y 9999999999999999.99.")]
    public decimal PrecioOfrecido { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El plazo de entrega no puede ser negativo.")]
    public int TiempoEntregaDias { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }
}
