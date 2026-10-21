namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE (un solo técnico). Mantiene los campos de la lista y anida sus
/// especialidades. La tabla intermedia TecnicoEspecialidad no se expone como tal:
/// se llega a ella con Include/ThenInclude y se conservan nivel y fecha.
/// </summary>
public record class TecnicoDetailDto
{
    public int IdTecnico { get; set; }
    public string? Identificacion { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Disponible { get; set; }
    public decimal TarifaHora { get; set; }
    public bool Activo { get; set; }
    public int CantidadEspecialidades { get; set; }

    // Especialidades anidadas (la tabla intermedia TecnicoEspecialidad no se construye).
    public List<EspecialidadTecnicoDto> Especialidades { get; set; } = new();
}
