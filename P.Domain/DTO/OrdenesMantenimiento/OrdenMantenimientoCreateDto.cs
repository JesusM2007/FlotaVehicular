using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

/// <summary>
/// DTO de ENTRADA para crear una solicitud de mantenimiento.
///
/// Refleja el alcance cerrado del modulo G (enunciado 5.5): solo crear y consultar.
/// Por eso NO tiene campo de estado ni de codigo:
///  - El estado lo asigna el servidor siempre en "Solicitada" (rubro G10).
///    Como la propiedad no existe en este DTO, el cliente no puede enviarla:
///    System.Text.Json descarta las propiedades desconocidas del cuerpo.
///  - El codigo correlativo tambien lo genera el servidor.
/// </summary>
public record class OrdenMantenimientoCreateDto
{
    /// <summary>Toda orden debe quedar vinculada a un unico activo valido y existente (G9).</summary>
    [Range(1, int.MaxValue, ErrorMessage = "El activo es obligatorio y debe existir.")]
    public int IdActivo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El tipo de mantenimiento debe existir.")]
    public int IdTipoMantenimiento { get; set; }

    [Required(ErrorMessage = "Debe indicar la prioridad de la solicitud.")]
    [StringLength(30)]
    [RegularExpression("^(Baja|Media|Alta|Critica)$", ErrorMessage = "La prioridad debe ser una de: Baja, Media, Alta o Critica.")]
    public string Prioridad { get; set; } = "";

    [Required(ErrorMessage = "Debe indicar el motivo de la solicitud.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "El motivo debe tener entre 10 y 2000 caracteres.")]
    public string Motivo { get; set; } = "";

    /// <summary>
    /// Opcional. Si no se envia, el servidor usa la fecha actual en UTC.
    /// En el Avance 1 no hay autenticacion (excluida por el enunciado 2.2), asi que
    /// no existe el concepto de "usuario en sesion".
    /// </summary>
    public DateTime? FechaSolicitud { get; set; }

    /// <summary>Opcional en esta etapa (campo minimo del rubro G1).</summary>
    public DateTime? FechaProgramada { get; set; }

    /// <summary>
    /// Opcional. Si no se envia se usa el usuario administrador del seed.
    /// Cuando exista autenticacion (Avance 2) este campo dejara de venir del cuerpo.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "El usuario solicitante debe existir.")]
    public int? IdUsuarioSolicitante { get; set; }
}
