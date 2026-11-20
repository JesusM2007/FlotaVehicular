using System.ComponentModel.DataAnnotations;

namespace P.Domain.DTO;

/// <summary>Filtros, orden y paginación para consultar técnicos.</summary>
public record class TecnicoSearchDto : IValidatableObject
{
    /// <summary>Texto opcional contenido en el nombre completo.</summary>
    /// <example>Ana</example>
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
    public string? Name { get; set; }

    /// <summary>Filtra por la especialidad asociada al técnico.</summary>
    /// <example>2</example>
    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser mayor que cero.")]
    public int? IdEspecialidad { get; set; }

    /// <summary>Filtra por disponibilidad operativa.</summary>
    /// <example>true</example>
    public bool? Disponible { get; set; }

    /// <summary>Campo de ordenamiento: nombre o tarifa.</summary>
    /// <example>nombre</example>
    public string SortBy { get; set; } = "nombre";

    /// <summary>Dirección del ordenamiento: asc o desc.</summary>
    /// <example>asc</example>
    public string SortDirection { get; set; } = "asc";

    /// <summary>Número de página, comenzando en uno.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "El número de página debe ser mayor que cero.")]
    public int PageNumber { get; set; } = 1;

    /// <summary>Cantidad de registros por página, entre 1 y 50.</summary>
    /// <example>10</example>
    [Range(1, 50, ErrorMessage = "El tamaño de página debe estar entre 1 y 50.")]
    public int PageSize { get; set; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!new[] { "nombre", "tarifa" }.Contains(SortBy, StringComparer.OrdinalIgnoreCase))
            yield return new ValidationResult("El ordenamiento debe ser nombre o tarifa.", [nameof(SortBy)]);
        if (!new[] { "asc", "desc" }.Contains(SortDirection, StringComparer.OrdinalIgnoreCase))
            yield return new ValidationResult("La dirección debe ser asc o desc.", [nameof(SortDirection)]);
        if ((long)(PageNumber - 1) * PageSize > int.MaxValue)
            yield return new ValidationResult("La página solicitada supera el límite permitido.", [nameof(PageNumber)]);
    }
}
