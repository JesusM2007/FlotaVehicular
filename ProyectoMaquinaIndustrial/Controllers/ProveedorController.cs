using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProveedorController : ApiControllerBase<ProveedorController>
{
    private readonly IProveedorService _service;

    public ProveedorController(IProveedorService service, ILogger<ProveedorController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idProveedor:int}")]
    public async Task<ActionResult<Result<ProveedorDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idProveedor, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
