namespace P.Domain.DTO;

/// <summary>Datos obtenidos de los claims de un token válido.</summary>
public record class CurrentUserDto
{
    public string? IdUsuario { get; set; }
    public string? Login { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Rol { get; set; }
}
