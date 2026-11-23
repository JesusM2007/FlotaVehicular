using P.Infraestructure.Interfaces;
using Microsoft.Extensions.Logging;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Implementation;

public class AuthService : IAuthService
{
    // Evita que el tiempo de respuesta revele si un usuario existe.
    private static readonly string DummyHash =
        BCrypt.Net.BCrypt.HashPassword("usuario-inexistente", workFactor: 12);

    private readonly IUsuarioRepository _repository;
    private readonly IJwtTokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUsuarioRepository repository,
        IJwtTokenService tokenService,
        ILogger<AuthService> logger)
    {
        _repository = repository;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(
        LoginRequestDto login,
        CancellationToken cancellationToken = default)
    {
        var userLogin = login.Login!.Trim();
        var usuario = await _repository.GetByLoginAsync(userLogin, cancellationToken);
        var validPassword = VerifyPassword(login.Password!, usuario?.PasswordHash ?? DummyHash);

        if (usuario is null || !validPassword || !usuario.Activo)
        {
            _logger.LogWarning("Login fallido para el usuario {Login}", userLogin);
            return Result<LoginResponseDto>.Failure(
                401,
                "Unauthorized",
                "Usuario o contraseña incorrectos.",
                "CREDENCIALES_INVALIDAS");
        }

        var rol = await _repository.GetRoleNameAsync(usuario.IdRol, cancellationToken) ?? string.Empty;
        await _repository.ActualizarUltimoAccesoAsync(usuario.IdUsuario, DateTime.UtcNow, cancellationToken);
        var (token, expiresAt) = _tokenService.CreateToken(
            usuario.IdUsuario,
            usuario.Login,
            usuario.NombreCompleto,
            rol);

        var data = new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            IdUsuario = usuario.IdUsuario,
            Login = usuario.Login,
            NombreCompleto = usuario.NombreCompleto,
            Rol = rol
        };

        _logger.LogInformation("Login correcto de {Login} con rol {Role}", usuario.Login, rol);
        return Result<LoginResponseDto>.Success(data, 200, "OK", "Inicio de sesión correcto.");
    }

    private bool VerifyPassword(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            _logger.LogWarning(
                "El hash guardado no es BCrypt; recree la base para aplicar el seeder de usuarios");
            return false;
        }
    }
}
