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

    [HttpGet("disponibles/by-especialidad/{idEspecialidad:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Consultar técnicos disponibles por especialidad")]
    [EndpointDescription("Devuelve solamente técnicos activos y disponibles que poseen la especialidad indicada. Sin coincidencias responde 200 con una lista vacía.")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetDisponiblesByEspecialidadAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetDisponiblesByEspecialidadAsync(idEspecialidad, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status201Created)]
    [EndpointSummary("Registrar técnico")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> AddAsync([FromBody] TecnicoGuardarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetTecnicoById", new { idTecnico = response.Data!.IdTecnico }, response);
    }

    [HttpPut("{idTecnico:int}")]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status200OK)]
    [EndpointSummary("Actualizar técnico")]
    [EndpointDescription("Actualiza sus datos, disponibilidad y tarifa; conserva sus especialidades y órdenes.")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        [FromBody] TecnicoGuardarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idTecnico, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpDelete("{idTecnico:int}")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Eliminar técnico")]
    [EndpointDescription("Elimina al técnico y sus asociaciones de especialidades. Responde 409 si tiene órdenes asociadas; no elimina especialidades ni historial de órdenes.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idTecnico, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost("{idTecnico:int}/especialidades")]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status201Created)]
    [EndpointSummary("Asociar especialidad a un técnico")]
    [EndpointDescription("Registra nivel de certificación y fecha de obtención. Responde 409 si la asociación ya existe y 404 si el técnico o la especialidad no existen.")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> AsociarEspecialidadAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        [FromBody] TecnicoEspecialidadCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AsociarEspecialidadAsync(idTecnico, dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetTecnicoById", new { idTecnico }, response);
    }

    [HttpDelete("{idTecnico:int}/especialidades/{idEspecialidad:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Desasociar especialidad de un técnico")]
    [EndpointDescription("Elimina solamente la relación y conserva el técnico y la especialidad. Responde 404 si el técnico o el vínculo no existen.")]
    public async Task<ActionResult<Result<bool>>> DesasociarEspecialidadAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidad,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DesasociarEspecialidadAsync(idTecnico, idEspecialidad, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
