using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenAprobacionDto
{
    [Required(ErrorMessage = "Debe indicar la fecha programada.")]
    public DateTime? FechaProgramada { get; set; }
}
