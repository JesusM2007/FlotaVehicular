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

    [HttpGet("{idProveedor:int}", Name = "GetProveedorById")]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor, CancellationToken cancellationToken = default)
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

    [HttpPost]
    [ProducesResponseType(typeof(Result<ProveedorDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Registrar un proveedor")]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> AddAsync([FromBody] ProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return StatusCode(result.Status, result);
        return CreatedAtRoute("GetProveedorById", new { idProveedor = result.Data!.IdProveedor }, result);
    }

    [HttpPut("{idProveedor:int}")]
    [ProducesResponseType(typeof(Result<ProveedorDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Actualizar un proveedor")]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> UpdateAsync([Range(1, int.MaxValue)] int idProveedor, [FromBody] ProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(idProveedor, dto, cancellationToken);
        return StatusCode(result.Status, result);
    }
}
