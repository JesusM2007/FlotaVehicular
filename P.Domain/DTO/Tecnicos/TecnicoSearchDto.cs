using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class TecnicoSearchDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser mayor que cero.")]
    public int? IdEspecialidad { get; set; }
    public bool? Disponible { get; set; }
}
