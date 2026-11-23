namespace P.Domain.DTO;

/// <summary>Datos de usuario para administración; nunca contiene contraseñas.</summary>
public record class UsuarioDto
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string NombreCompleto { get; set; } = "";
    public string Login { get; set; } = "";
    public string Rol { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaUltimoAcceso { get; set; }
    public bool TieneActividad { get; set; }
}
