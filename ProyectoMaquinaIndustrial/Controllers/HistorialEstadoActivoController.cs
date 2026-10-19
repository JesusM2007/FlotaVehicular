using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HistorialEstadoActivoController : ApiControllerBase<HistorialEstadoActivoController>
{
    private readonly IHistorialEstadoActivoService _service;

    public HistorialEstadoActivoController(IHistorialEstadoActivoService service, ILogger<HistorialEstadoActivoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idHistorialEstadoActivo:int}")]
    public async Task<ActionResult<Result<HistorialEstadoActivoDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idHistorialEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idHistorialEstadoActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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

    [HttpGet("{observacion}/Observacion")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> FindByObservacionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByObservacionAsync(observacion, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-activo/{idActivo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetByActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByActivoAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-anterior/{idEstadoAnterior:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetByEstadoAnteriorAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-nuevo/{idEstadoNuevo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetByEstadoNuevoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-usuario/{idUsuario:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetByUsuarioAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioAsync(idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
