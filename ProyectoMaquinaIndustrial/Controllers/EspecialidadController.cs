using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EspecialidadController : ApiControllerBase<EspecialidadController>
{
    private readonly IEspecialidadService _service;

    public EspecialidadController(IEspecialidadService service, ILogger<EspecialidadController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idEspecialidad:int}", Name = "GetEspecialidadById")]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idEspecialidad, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("Count")]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{name}/Name")]
    public async Task<ActionResult<Result<IReadOnlyList<EspecialidadDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{description}/exists")]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<EspecialidadDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar una especialidad")]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> AddAsync([FromBody] EspecialidadCreateDto especialidad, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddAsync(especialidad, cancellationToken);
        if (!result.IsSuccess)
            return StatusCode(result.Status, result);
        return CreatedAtRoute("GetEspecialidadById", new { idEspecialidad = result.Data!.IdEspecialidad }, result);
    }

    [HttpPut("{idEspecialidad:int}")]
    [ProducesResponseType(typeof(Result<EspecialidadDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar una especialidad")]
    [EndpointDescription("Conserva las asociaciones con técnicos y tipos de mantenimiento.")]
    public async Task<ActionResult<Result<EspecialidadDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue)] int idEspecialidad, [FromBody] EspecialidadUpdateDto especialidad, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(idEspecialidad, especialidad, cancellationToken);
        return StatusCode(result.Status, result);
    }
}
