namespace P.Domain.DTO;

/// <summary>Token y datos básicos devueltos después de un inicio de sesión correcto.</summary>
public record class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAt { get; set; }
    public int IdUsuario { get; set; }
    public string Login { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string Rol { get; set; } = null!;
}
