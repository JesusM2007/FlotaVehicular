using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RepuestoProveedorController : ControllerBase
{
    private readonly IRepuestoProveedorService _service;

    public RepuestoProveedorController(IRepuestoProveedorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idRepuesto:int}/{idProveedor:int}")]
    public async Task<ActionResult<RepuestoProveedorDto>> GetByIdAsync(int idRepuesto, int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync((idRepuesto, idProveedor), cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("{descripcion}/Descripcion")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> FindByDescripcionAsync(string descripcion, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByDescripcionAsync(descripcion, cancellationToken);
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

    [HttpGet("by-repuesto/{idRepuesto:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByRepuestoAsync(idRepuesto, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-proveedor/{idProveedor:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetByProveedorAsync(int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByProveedorAsync(idProveedor, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        if (price < 0)
            return BadRequest("El costo o tarifa no puede ser negativo.");

        var response = await _service.GetPriceAsync(price, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<IReadOnlyList<RepuestoProveedorDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
