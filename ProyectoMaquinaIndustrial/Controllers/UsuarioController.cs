using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ApiControllerBase<UsuarioController>
{
    private readonly IUsuarioService _service;

    public UsuarioController(IUsuarioService service, ILogger<UsuarioController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idUsuario:int}")]
    public async Task<ActionResult<Result<UsuarioDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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

    [HttpGet("{name}/Name")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-rol/{idRol:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetByRolAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRol, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByRolAsync(idRol, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{login}/Login")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> FindByLoginAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string login, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByLoginAsync(login, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("Activos")]
    public async Task<ActionResult<Result<IReadOnlyList<UsuarioDto>>>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetActivosAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }
}
