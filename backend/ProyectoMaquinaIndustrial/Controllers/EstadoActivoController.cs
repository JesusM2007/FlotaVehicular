using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

/// <summary>Consulta el catálogo de estados de los activos.</summary>
[Route("api/EstadosActivo")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class EstadoActivoController : ApiControllerBase<EstadoActivoController>
{
    private readonly IEstadoActivoService _service;

    public EstadoActivoController(IEstadoActivoService service, ILogger<EstadoActivoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista los estados de activo.</summary>
    [EndpointSummary("Listar estados de activo")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoActivoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoActivoDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un estado de activo por identificador.</summary>
    [EndpointSummary("Consultar detalle de estado de activo")]
    [HttpGet("{idEstadoActivo:int}")]
    [ProducesResponseType(typeof(Result<EstadoActivoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<EstadoActivoDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idEstadoActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista los estados de activo ordenados descendentemente.</summary>
    [EndpointSummary("Listar estados de activo en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoActivoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoActivoDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista estados de activo de forma paginada.</summary>
    [EndpointSummary("Listar estados de activo con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoActivoDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoActivoDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los estados de activo.</summary>
    [EndpointSummary("Contar estados de activo")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca estados de activo por nombre.</summary>
    [EndpointSummary("Buscar estados de activo por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EstadoActivoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EstadoActivoDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
