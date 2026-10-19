using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LecturaUsoActivoController : ApiControllerBase<LecturaUsoActivoController>
{
    private readonly ILecturaUsoActivoService _service;

    public LecturaUsoActivoController(ILecturaUsoActivoService service, ILogger<LecturaUsoActivoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaUsoActivoDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idLecturaUsoActivo:int}")]
    public async Task<ActionResult<Result<LecturaUsoActivoDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idLecturaUsoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idLecturaUsoActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaUsoActivoDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaUsoActivoDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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

    [HttpGet("by-activo/{idActivo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaUsoActivoDto>>>> GetByActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByActivoAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-usuario-registro/{idUsuarioRegistro:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaUsoActivoDto>>>> GetByUsuarioRegistroAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idUsuarioRegistro, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByUsuarioRegistroAsync(idUsuarioRegistro, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
