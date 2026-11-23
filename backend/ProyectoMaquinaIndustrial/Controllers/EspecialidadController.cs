using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Especialidades")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class EspecialidadController : ApiControllerBase<EspecialidadController>
{
    private readonly IEspecialidadService _service;

    public EspecialidadController(IEspecialidadService service, ILogger<EspecialidadController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista las especialidades registradas.</summary>
    /// <response code="200">Devuelve las especialidades.</response>
    [EndpointSummary("Listar especialidades")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EspecialidadListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta una especialidad por identificador.</summary>
    /// <param name="idEspecialidad" example="3">Identificador de la especialidad.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve la especialidad.</response>
    /// <response code="404">La especialidad no existe.</response>
    [EndpointSummary("Consultar detalle de especialidad")]
    [HttpGet("{idEspecialidad:int}", Name = "GetEspecialidadById")]
    [ProducesResponseType(typeof(Result<EspecialidadListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idEspecialidad, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista especialidades en orden descendente.</summary>
    [EndpointSummary("Listar especialidades en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EspecialidadListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista especialidades de forma paginada.</summary>
    /// <param name="pagination" example="{ &quot;pageNumber&quot;: 1, &quot;pageSize&quot;: 20 }">Página solicitada.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Listar especialidades con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EspecialidadListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta las especialidades.</summary>
    [EndpointSummary("Contar especialidades")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca especialidades por nombre.</summary>
    /// <param name="name" example="Hidráulica">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Buscar especialidades por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EspecialidadListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Comprueba si existe una descripción.</summary>
    /// <param name="description" example="Sistemas hidráulicos">Descripción a comprobar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Comprobar si existe especialidad por descripción")]
    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Registra una especialidad.</summary>
    /// <remarks>El nombre debe ser único.</remarks>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<EspecialidadDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar especialidad")]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> AddAsync([FromBody] EspecialidadCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetEspecialidadById", new { idEspecialidad = response.Data!.IdEspecialidad }, response);
    }

    /// <summary>Actualiza una especialidad existente.</summary>
    /// <remarks>El nombre debe seguir siendo único.</remarks>
    [HttpPut("{idEspecialidad:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<EspecialidadDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar especialidad")]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad,
        [FromBody] EspecialidadUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idEspecialidad, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Elimina una especialidad sin relaciones activas.</summary>
    [HttpDelete("{idEspecialidad:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar especialidad")]
    [EndpointDescription("Responde 409 si tiene técnicos o tipos de mantenimiento asociados.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idEspecialidad, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
