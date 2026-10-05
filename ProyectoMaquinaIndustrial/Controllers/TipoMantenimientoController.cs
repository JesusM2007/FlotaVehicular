using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipoMantenimientoController : ControllerBase
{
    private readonly ITipoMantenimientoService _service;

    public TipoMantenimientoController(ITipoMantenimientoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TipoMantenimientoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idTipoMantenimiento:int}")]
    public async Task<ActionResult<TipoMantenimientoDto>> GetByIdAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idTipoMantenimiento, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<TipoMantenimientoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<TipoMantenimientoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<IReadOnlyList<TipoMantenimientoDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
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

    [HttpGet("by-especialidad-requerida/{idEspecialidadRequerida:int}")]
    public async Task<ActionResult<IReadOnlyList<TipoMantenimientoDto>>> GetByEspecialidadRequeridaAsync(int idEspecialidadRequerida, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEspecialidadRequeridaAsync(idEspecialidadRequerida, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
