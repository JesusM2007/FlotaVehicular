using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Usuarios")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
public class UsuarioController : ApiControllerBase<UsuarioController>
{
    private readonly IUsuarioService _service;

    public UsuarioController(IUsuarioService service, ILogger<UsuarioController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista usuarios y permite filtrar por rol y estado.</summary>
    [HttpGet]
    [EndpointSummary("Listar usuarios")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<UsuarioDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetAllAsync(
        [FromQuery][Range(1, int.MaxValue, ErrorMessage = "Debe indicar un rol válido.")] int? idRol = null,
        [FromQuery] bool? activo = null,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(idRol, activo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("roles")]
    [EndpointSummary("Listar roles para la administración de usuarios")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RolDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<RolDto>>>> GetRolesAsync(CancellationToken cancellationToken)
    {
        var response = await _service.GetRolesAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un usuario sin exponer su contraseña.</summary>
    [HttpGet("{id:int}", Name = "GetUsuarioById")]
    [EndpointSummary("Consultar usuario por identificador")]
    [ProducesResponseType(typeof(Result<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<UsuarioDto>>> GetByIdAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Registra un usuario activo con contraseña BCrypt.</summary>
    [HttpPost]
    [EndpointSummary("Registrar usuario")]
    [ProducesResponseType(typeof(Result<UsuarioDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<Result<UsuarioDto>>> AddAsync([FromBody] UsuarioCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess)
            return StatusCode(response.Status, response);
        return CreatedAtRoute("GetUsuarioById", new { id = response.Data!.IdUsuario }, response);
    }

    /// <summary>Modifica un usuario; una contraseña vacía conserva la actual.</summary>
    [HttpPut("{id:int}")]
    [EndpointSummary("Modificar usuario")]
    [EndpointDescription("Responde 409 si el login está duplicado o el administrador intenta quitarse su propio rol.")]
    [ProducesResponseType(typeof(Result<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<UsuarioDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id,
        [FromBody] UsuarioUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var idUsuario) || idUsuario <= 0)
            return StatusCode(401, Result<UsuarioDto>.Failure(401, "Unauthorized", "El token no identifica al usuario.", "AUTENTICACION_REQUERIDA"));
        var response = await _service.UpdateAsync(id, dto, idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Activa un usuario sin modificar sus demás datos.</summary>
    [HttpPut("{id:int}/activar")]
    [EndpointSummary("Activar usuario")]
    [ProducesResponseType(typeof(Result<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<UsuarioDto>>> ActivarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var idUsuario) || idUsuario <= 0)
            return StatusCode(401, Result<UsuarioDto>.Failure(401, "Unauthorized", "El token no identifica al usuario.", "AUTENTICACION_REQUERIDA"));
        var response = await _service.CambiarEstadoAsync(id, true, idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Desactiva lógicamente un usuario; impide la desactivación propia.</summary>
    [HttpPut("{id:int}/desactivar")]
    [EndpointSummary("Desactivar usuario")]
    [ProducesResponseType(typeof(Result<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<UsuarioDto>>> DesactivarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var idUsuario) || idUsuario <= 0)
            return StatusCode(401, Result<UsuarioDto>.Failure(401, "Unauthorized", "El token no identifica al usuario.", "AUTENTICACION_REQUERIDA"));
        var response = await _service.CambiarEstadoAsync(id, false, idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
