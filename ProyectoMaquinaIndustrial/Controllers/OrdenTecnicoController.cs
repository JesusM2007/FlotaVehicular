using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenTecnicoController : ControllerBase
{
    private readonly IOrdenTecnicoService _service;

    public OrdenTecnicoController(IOrdenTecnicoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idOrdenMantenimiento:int}/{idTecnico:int}")]
    public async Task<ActionResult<OrdenTecnicoDto>> GetByIdAsync(int idOrdenMantenimiento, int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync((idOrdenMantenimiento, idTecnico), cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("by-orden-mantenimiento/{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-tecnico/{idTecnico:int}")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByTecnicoAsync(idTecnico, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        if (price < 0)
            return BadRequest("El costo o tarifa no puede ser negativo.");

        var response = await _service.GetPriceAsync(price, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<IReadOnlyList<OrdenTecnicoDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
