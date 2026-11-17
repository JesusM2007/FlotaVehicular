using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Controllers;

/// <summary>Autenticación de usuarios mediante JSON Web Tokens.</summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class AuthController : ApiControllerBase<AuthController>
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service, ILogger<AuthController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Valida las credenciales y devuelve un token JWT.</summary>
    [EndpointSummary("Iniciar sesión")]
    [HttpPost("login")]
    [ProducesResponseType(typeof(Result<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Result<LoginResponseDto>>> LoginAsync(
        [FromBody] LoginRequestDto login,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.LoginAsync(login, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Devuelve los datos contenidos en el token enviado.</summary>
    [EndpointSummary("Consultar usuario autenticado")]
    [HttpGet("me")]
    [ProducesResponseType(typeof(Result<CurrentUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
    public ActionResult<Result<CurrentUserDto>> Me()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var unauthorized = Result<CurrentUserDto>.Failure(
                401,
                "Unauthorized",
                "Token ausente, inválido o vencido.",
                "TOKEN_INVALIDO");
            return StatusCode(unauthorized.Status, unauthorized);
        }

        var data = new CurrentUserDto
        {
            IdUsuario = User.FindFirst("sub")?.Value,
            Login = User.FindFirst("name")?.Value,
            NombreCompleto = User.FindFirst("fullName")?.Value,
            Rol = User.FindFirst("role")?.Value
        };
        return Ok(Result<CurrentUserDto>.Success(data));
    }
}
