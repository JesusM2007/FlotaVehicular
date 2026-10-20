using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class RepuestoProveedorCreateDto : RepuestoProveedorGuardarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El proveedor debe ser un identificador positivo.")]
    public int IdProveedor { get; set; }
}
