using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

/// <summary>Consulta el catálogo de tipos de mantenimiento.</summary>
[Route("api/TiposMantenimiento")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class TipoMantenimientoController : ApiControllerBase<TipoMantenimientoController>
{
    private readonly ITipoMantenimientoService _service;

    public TipoMantenimientoController(ITipoMantenimientoService service, ILogger<TipoMantenimientoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista los tipos de mantenimiento.</summary>
    [EndpointSummary("Listar tipos de mantenimiento")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TipoMantenimientoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TipoMantenimientoDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un tipo de mantenimiento por identificador.</summary>
    [EndpointSummary("Consultar detalle de tipo de mantenimiento")]
    [HttpGet("{idTipoMantenimiento:int}")]
    [ProducesResponseType(typeof(Result<TipoMantenimientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<TipoMantenimientoDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idTipoMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista los tipos de mantenimiento ordenados descendentemente.</summary>
    [EndpointSummary("Listar tipos de mantenimiento en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TipoMantenimientoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TipoMantenimientoDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista tipos de mantenimiento de forma paginada.</summary>
    [EndpointSummary("Listar tipos de mantenimiento con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TipoMantenimientoDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<TipoMantenimientoDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los tipos de mantenimiento.</summary>
    [EndpointSummary("Contar tipos de mantenimiento")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca tipos de mantenimiento por nombre.</summary>
    [EndpointSummary("Buscar tipos de mantenimiento por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TipoMantenimientoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TipoMantenimientoDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Comprueba si existe una descripción de mantenimiento.</summary>
    [EndpointSummary("Comprobar si existe tipo de mantenimiento por descripción")]
    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista tipos que requieren una especialidad concreta.</summary>
    [EndpointSummary("Filtrar tipos de mantenimiento por especialidad requerida")]
    [HttpGet("by-especialidad-requerida/{idEspecialidadRequerida:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TipoMantenimientoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<TipoMantenimientoDto>>>> GetByEspecialidadRequeridaAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEspecialidadRequerida, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEspecialidadRequeridaAsync(idEspecialidadRequerida, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
