using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HistorialEstadoOrdenController : ApiControllerBase<HistorialEstadoOrdenController>
{
    private readonly IHistorialEstadoOrdenService _service;

    public HistorialEstadoOrdenController(IHistorialEstadoOrdenService service, ILogger<HistorialEstadoOrdenController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idHistorialEstadoOrden:int}")]
    public async Task<ActionResult<Result<HistorialEstadoOrdenDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idHistorialEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idHistorialEstadoOrden, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> FindByObservacionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByObservacionAsync(observacion, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-orden-mantenimiento/{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetByOrdenMantenimientoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-anterior/{idEstadoAnterior:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetByEstadoAnteriorAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-nuevo/{idEstadoNuevo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetByEstadoNuevoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-usuario/{idUsuario:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetByUsuarioAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioAsync(idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
