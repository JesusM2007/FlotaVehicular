using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

/// <summary>Consulta el catálogo de estados de las órdenes.</summary>
[Route("api/EstadosOrden")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class EstadoOrdenController : ApiControllerBase<EstadoOrdenController>
{
    private readonly IEstadoOrdenService _service;

    public EstadoOrdenController(IEstadoOrdenService service, ILogger<EstadoOrdenController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista los estados de orden.</summary>
    [EndpointSummary("Listar estados de orden")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoOrdenDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoOrdenDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un estado de orden por identificador.</summary>
    [EndpointSummary("Consultar detalle de estado de orden")]
    [HttpGet("{idEstadoOrden:int}")]
    [ProducesResponseType(typeof(Result<EstadoOrdenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EstadoOrdenDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idEstadoOrden, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista los estados de orden ordenados descendentemente.</summary>
    [EndpointSummary("Listar estados de orden en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoOrdenDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoOrdenDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista estados de orden de forma paginada.</summary>
    [EndpointSummary("Listar estados de orden con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoOrdenDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoOrdenDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los estados de orden.</summary>
    [EndpointSummary("Contar estados de orden")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca estados de orden por nombre.</summary>
    [EndpointSummary("Buscar estados de orden por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoOrdenDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoOrdenDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
