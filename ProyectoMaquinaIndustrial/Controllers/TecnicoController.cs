using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TecnicoController : ApiControllerBase<TecnicoController>
{
    private readonly ITecnicoService _service;

    public TecnicoController(ITecnicoService service, ILogger<TecnicoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    [EndpointSummary("Listar técnicos")]
    [EndpointDescription("Filtros opcionales combinables: idEspecialidad y disponible (true o false). Sin coincidencias devuelve una lista vacía.")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetAllAsync([FromQuery] TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var response = search.IdEspecialidad.HasValue || search.Disponible.HasValue
            ? await _service.SearchAsync(search, cancellationToken)
            : await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idTecnico:int}", Name = "GetTecnicoById")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idTecnico, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetPriceAsync([Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo o tarifa no puede ser negativo.")] decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPriceAsync(price, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar un técnico")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> AddAsync([FromBody] TecnicoCreateDto tecnico, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddAsync(tecnico, cancellationToken);
        if (!result.IsSuccess)
            return StatusCode(result.Status, result);
        return CreatedAtRoute("GetTecnicoById", new { idTecnico = result.Data!.IdTecnico }, result);
    }

    [HttpPut("{idTecnico:int}")]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar un técnico")]
    [EndpointDescription("Actualiza sus datos y disponibilidad. Conserva sus especialidades y su estado Activo.")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue)] int idTecnico, [FromBody] TecnicoUpdateDto tecnico, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(idTecnico, tecnico, cancellationToken);
        return StatusCode(result.Status, result);
    }

    [HttpPost("{idTecnico:int}/especialidades")]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Asociar una especialidad a un técnico")]
    [EndpointDescription("Recibe la especialidad, el nivel de certificación y la fecha de obtención. Devuelve 409 si la asociación ya existe.")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> AddEspecialidadAsync(
        [Range(1, int.MaxValue)] int idTecnico, [FromBody] TecnicoEspecialidadCreateDto especialidad, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddEspecialidadAsync(idTecnico, especialidad, cancellationToken);
        return StatusCode(result.Status, result);
    }

    [HttpDelete("{idTecnico:int}/especialidades/{idEspecialidad:int}")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Desasociar una especialidad de un técnico")]
    public async Task<ActionResult<Result<int>>> RemoveEspecialidadAsync(
        [Range(1, int.MaxValue)] int idTecnico, [Range(1, int.MaxValue)] int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveEspecialidadAsync(idTecnico, idEspecialidad, cancellationToken);
        return StatusCode(result.Status, result);
    }
}
