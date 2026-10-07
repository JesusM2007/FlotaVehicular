using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenMantenimientoController : ControllerBase
{
    private readonly IOrdenMantenimientoService _service;

    public OrdenMantenimientoController(IOrdenMantenimientoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<OrdenMantenimientoDetailDto>> GetByIdAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idOrdenMantenimiento, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100 || (long)(pageNumber - 1) * pageSize > int.MaxValue)
            return BadRequest("La paginación no es válida: revisa el número de página y usa un tamaño de 1 a 100.");

        var response = await _service.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("Count")]
    public async Task<ActionResult<int>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{codigo}/Codigo")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByCodigoAsync(codigo, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-activo/{idActivo:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByActivoAsync(idActivo, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-tipo-mantenimiento/{idTipoMantenimiento:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-estado-orden/{idEstadoOrden:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-usuario-solicitante/{idUsuarioSolicitante:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioSolicitanteAsync(idUsuarioSolicitante, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        if (price < 0)
            return BadRequest("El costo o tarifa no puede ser negativo.");

        var response = await _service.GetPriceAsync(price, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<IReadOnlyList<OrdenMantenimientoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
