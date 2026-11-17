namespace P.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(
        int idUsuario,
        string login,
        string nombreCompleto,
        string rol);
}
