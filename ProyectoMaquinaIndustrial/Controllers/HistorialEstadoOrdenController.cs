using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HistorialEstadoOrdenController : ControllerBase
{
    private readonly IHistorialEstadoOrdenService _service;

    public HistorialEstadoOrdenController(IHistorialEstadoOrdenService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idHistorialEstadoOrden:int}")]
    public async Task<ActionResult<HistorialEstadoOrdenDto>> GetByIdAsync(int idHistorialEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idHistorialEstadoOrden, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("{observacion}/Observacion")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(observacion))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByObservacionAsync(observacion, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-orden-mantenimiento/{idOrdenMantenimiento:int}")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-estado-anterior/{idEstadoAnterior:int}")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-estado-nuevo/{idEstadoNuevo:int}")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-usuario/{idUsuario:int}")]
    public async Task<ActionResult<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioAsync(idUsuario, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
