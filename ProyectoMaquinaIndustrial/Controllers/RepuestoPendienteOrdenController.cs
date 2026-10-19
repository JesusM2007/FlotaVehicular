using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RepuestoPendienteOrdenController : ApiControllerBase<RepuestoPendienteOrdenController>
{
    private readonly IRepuestoPendienteOrdenService _service;

    public RepuestoPendienteOrdenController(IRepuestoPendienteOrdenService service, ILogger<RepuestoPendienteOrdenController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idRepuestoPendienteOrden:int}")]
    public async Task<ActionResult<Result<RepuestoPendienteOrdenDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuestoPendienteOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idRepuestoPendienteOrden, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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

    [HttpGet("{estado}/Estado")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> FindByEstadoAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string estado, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByEstadoAsync(estado, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-orden-mantenimiento/{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> GetByOrdenMantenimientoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-repuesto/{idRepuesto:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>>> GetByRepuestoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByRepuestoAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
