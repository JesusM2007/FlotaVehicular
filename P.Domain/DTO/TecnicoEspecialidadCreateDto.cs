using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

public record class TecnicoEspecialidadCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser un identificador positivo.")]
    public int IdEspecialidad { get; set; }

    [Required(ErrorMessage = "El nivel de certificación es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nivel debe tener entre 2 y 100 caracteres.")]
    public string NivelCertificacion { get; set; } = "";

    [Required(ErrorMessage = "La fecha de obtención es obligatoria.")]
    public DateTime? FechaObtencion { get; set; }
}
