using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenRepuestoCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El repuesto debe ser un identificador positivo.")]
    public int IdRepuesto { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "La cantidad debe estar entre 0.01 y 999999.99.")]
    public decimal Cantidad { get; set; }
}
