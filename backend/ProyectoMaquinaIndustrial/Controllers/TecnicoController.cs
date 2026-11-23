using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Tecnicos")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class TecnicoController : ApiControllerBase<TecnicoController>
{
    private readonly ITecnicoService _service;

    public TecnicoController(ITecnicoService service, ILogger<TecnicoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista técnicos y aplica los filtros opcionales enviados.</summary>
    /// <response code="200">Devuelve técnicos o una lista vacía.</response>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar técnicos")]
    [EndpointDescription("Filtros opcionales combinables: idEspecialidad y disponible (true o false). Sin coincidencias devuelve una lista vacía.")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetAllAsync([FromQuery] TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var response = search.IdEspecialidad.HasValue || search.Disponible.HasValue || !string.IsNullOrWhiteSpace(search.Name)
            ? await _service.SearchAsync(search, cancellationToken)
            : await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca técnicos con filtros y paginación.</summary>
    /// <response code="200">Devuelve resultados paginados.</response>
    /// <response code="400">Los filtros o la paginación no son válidos.</response>
    [HttpGet("search")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Buscar técnicos con filtros y paginación")]
    [EndpointDescription("Filtra por nombre, especialidad y disponibilidad; permite ordenar por nombre o tarifa y devuelve metadatos de paginación. Sin coincidencias responde 200 con data vacía.")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> SearchAsync([FromQuery] TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var response = await _service.SearchAsync(search, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta el detalle de un técnico.</summary>
    /// <param name="idTecnico" example="7">Identificador del técnico.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve el técnico.</response>
    /// <response code="404">El técnico no existe.</response>
    [EndpointSummary("Consultar detalle de técnico")]
    [HttpGet("{idTecnico:int}", Name = "GetTecnicoById")]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idTecnico, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista técnicos ordenados descendentemente.</summary>
    [EndpointSummary("Listar técnicos en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista técnicos de forma paginada.</summary>
    [EndpointSummary("Listar técnicos con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los técnicos registrados.</summary>
    [EndpointSummary("Contar técnicos")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca técnicos por nombre.</summary>
    /// <param name="name" example="Carlos">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Buscar técnicos por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista técnicos cuya tarifa supera el valor indicado.</summary>
    /// <param name="price" example="50">Tarifa mínima.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Filtrar técnicos por tarifa mínima")]
    [HttpGet("{price:decimal}/PriceHigher")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetPriceAsync([Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo o tarifa no puede ser negativo.")] decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPriceAsync(price, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Obtiene los diez técnicos de mayor tarifa.</summary>
    [EndpointSummary("Listar los diez técnicos de mayor tarifa")]
    [HttpGet("TopPrice")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoListDto>>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta técnicos disponibles por especialidad.</summary>
    /// <param name="idEspecialidad" example="3">Identificador de la especialidad.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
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

    /// <summary>Registra un técnico.</summary>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar técnico")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> AddAsync([FromBody] TecnicoCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetTecnicoById", new { idTecnico = response.Data!.IdTecnico }, response);
    }

    /// <summary>Actualiza los datos de un técnico.</summary>
    [HttpPut("{idTecnico:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar técnico")]
    [EndpointDescription("Actualiza sus datos, disponibilidad y tarifa; conserva sus especialidades y órdenes.")]
    public async Task<ActionResult<Result<TecnicoDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        [FromBody] TecnicoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idTecnico, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Elimina un técnico.</summary>
    [HttpDelete("{idTecnico:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar técnico")]
    [EndpointDescription("Elimina al técnico y sus asociaciones de especialidades. Responde 409 si tiene órdenes asociadas; no elimina especialidades ni historial de órdenes.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTecnico,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idTecnico, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Asocia una especialidad a un técnico.</summary>
    /// <remarks>La asociación debe ser única.</remarks>
    [HttpPost("{idTecnico:int}/especialidades")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<TecnicoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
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

    /// <summary>Desasocia una especialidad de un técnico.</summary>
    [HttpDelete("{idTecnico:int}/especialidades/{idEspecialidad:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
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
