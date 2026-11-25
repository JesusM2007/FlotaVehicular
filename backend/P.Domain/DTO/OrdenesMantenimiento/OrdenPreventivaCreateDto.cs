using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record OrdenPreventivaCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de mantenimiento preventivo.")]
    public int IdTipoMantenimiento { get; set; }
}
