using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TecnicoEspecialidadController : ControllerBase
{
    private readonly ITecnicoEspecialidadService _service;

    public TecnicoEspecialidadController(ITecnicoEspecialidadService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idTecnico:int}/{idEspecialidad:int}")]
    public async Task<ActionResult<TecnicoEspecialidadDto>> GetByIdAsync(int idTecnico, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync((idTecnico, idEspecialidad), cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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

    [HttpGet("{nivelCertificacion}/NivelCertificacion")]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> FindByNivelCertificacionAsync(string nivelCertificacion, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nivelCertificacion))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByNivelCertificacionAsync(nivelCertificacion, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-tecnico/{idTecnico:int}")]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByTecnicoAsync(idTecnico, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-especialidad/{idEspecialidad:int}")]
    public async Task<ActionResult<IReadOnlyList<TecnicoEspecialidadDto>>> GetByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEspecialidadAsync(idEspecialidad, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
