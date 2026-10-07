namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas. Todos los campos coinciden por nombre con la
/// entidad, así que Mapster los copia por convención, sin configuración.
/// </summary>
public record class TecnicoListDto
{
    public int IdTecnico { get; set; }
    public string? Identificacion { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Disponible { get; set; }
    public decimal TarifaHora { get; set; }
    public bool Activo { get; set; }
}
