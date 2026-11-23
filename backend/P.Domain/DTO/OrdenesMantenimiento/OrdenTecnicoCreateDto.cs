using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class OrdenTecnicoCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El técnico debe ser un identificador positivo.")]
    public int IdTecnico { get; set; }
}
