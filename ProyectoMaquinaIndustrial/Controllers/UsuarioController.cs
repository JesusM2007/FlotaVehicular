using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuarioController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{idUsuario:int}")]
    public async Task<ActionResult<UsuarioDto>> GetByIdAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idUsuario, cancellationToken);
        if (response is null)
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByNameAsync(name, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("by-rol/{idRol:int}")]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByRolAsync(idRol, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("{login}/Login")]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> FindByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(login))
            return BadRequest("Debe indicar el texto a buscar.");

        var response = await _service.FindByLoginAsync(login, cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }

    [HttpGet("Activos")]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetActivosAsync(cancellationToken);
        if (!response.Any())
            return NotFound("No se encontraron registros.");

        return Ok(response);
    }
}
