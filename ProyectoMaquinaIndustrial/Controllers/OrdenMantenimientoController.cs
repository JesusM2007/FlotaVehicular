using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenMantenimientoController : ApiControllerBase<OrdenMantenimientoController>
{
    private readonly IOrdenMantenimientoService _service;

    public OrdenMantenimientoController(IOrdenMantenimientoService service, ILogger<OrdenMantenimientoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idOrdenMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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

    [HttpGet("{codigo}/Codigo")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> FindByCodigoAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string codigo, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByCodigoAsync(codigo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-activo/{idActivo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByActivoAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-tipo-mantenimiento/{idTipoMantenimiento:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByTipoMantenimientoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-orden/{idEstadoOrden:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByEstadoOrdenAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-usuario-solicitante/{idUsuarioSolicitante:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByUsuarioSolicitanteAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioSolicitanteAsync(idUsuarioSolicitante, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetPriceAsync([Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo o tarifa no puede ser negativo.")] decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPriceAsync(price, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }
}
