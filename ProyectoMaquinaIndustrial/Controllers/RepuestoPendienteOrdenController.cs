using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RepuestoPendienteOrdenController : ControllerBase
{
    private readonly IRepuestoPendienteOrdenService _service;

    public RepuestoPendienteOrdenController(IRepuestoPendienteOrdenService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idRepuestoPendienteOrden:int}")]
    public async Task<ActionResult<RepuestoPendienteOrdenDto>> GetByIdAsync(int idRepuestoPendienteOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idRepuestoPendienteOrden, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("{estado}/Estado")]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(estado))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByEstadoAsync(estado, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-orden-mantenimiento/{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-repuesto/{idRepuesto:int}")]
    public async Task<ActionResult<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByRepuestoAsync(idRepuesto, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
