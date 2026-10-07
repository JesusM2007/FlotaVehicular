using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActivoController : ControllerBase
{
    private readonly IActivoService _service;

    public ActivoController(IActivoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idActivo:int}")]
    public async Task<ActionResult<ActivoDetailDto>> GetByIdAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idActivo, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("{name}/Name")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByNameAsync(name, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{description}/exists")]
    public async Task<ActionResult<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(description))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return Ok(response);
    }

    [HttpGet("by-categoria-activo/{idCategoriaActivo:int}")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-estado-activo/{idEstadoActivo:int}")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        if (price < 0)
            return BadRequest("El costo o tarifa no puede ser negativo.");

        var response = await _service.GetPriceAsync(price, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
