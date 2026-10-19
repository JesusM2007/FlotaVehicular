using System.ComponentModel.DataAnnotations;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriaActivoController : ApiControllerBase<CategoriaActivoController>
{
    private readonly ICategoriaActivoService _service;

    public CategoriaActivoController(ICategoriaActivoService service, ILogger<CategoriaActivoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar categorias de activo")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{id:int}", Name = "GetCategoriaActivoById")]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar detalle de una categoria")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar categorias ordenadas por nombre descendente")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Listar categorias con paginacion")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Contar categorias de activo")]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Buscar categorias por nombre")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Verificar si existe una descripcion")]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    // =====================================================================
    // ESCRITURAS (rubros D2, D7, D8)
    // =====================================================================
    [HttpPost]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar una categoria de activo")]
    [EndpointDescription("El nombre debe ser unico. Responde 409 si ya existe.")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> CrearAsync([FromBody] CategoriaActivoCrearDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.CrearAsync(dto, cancellationToken);
        if (!response.IsSuccess)
            return StatusCode(response.Status, response);

        return CreatedAtRoute("GetCategoriaActivoById", new { id = response.Data!.IdCategoriaActivo }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar una categoria de activo")]
    [EndpointDescription("El nombre debe ser unico. Responde 409 si ya existe. 404 si no existe.")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> ActualizarAsync([FromRoute][Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, [FromBody] CategoriaActivoActualizarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.ActualizarAsync(id, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar una categoria de activo")]
    [EndpointDescription("Responde 409 si tiene activos asociados. 404 si no existe.")]
    public async Task<ActionResult<Result<int>>> EliminarAsync([FromRoute][Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, CancellationToken cancellationToken = default)
    {
        var response = await _service.EliminarAsync(id, cancellationToken);
        return StatusCode(response.Status, response);
    }
}