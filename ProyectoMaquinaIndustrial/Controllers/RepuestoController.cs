using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RepuestoController : ApiControllerBase<RepuestoController>
{
    private readonly IRepuestoService _service;

    public RepuestoController(IRepuestoService service, ILogger<RepuestoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idRepuesto:int}", Name = "GetRepuestoById")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{description}/exists")]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar un repuesto")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> AddAsync([FromBody] RepuestoCreateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return StatusCode(result.Status, result);
        return CreatedAtRoute("GetRepuestoById", new { idRepuesto = result.Data!.IdRepuesto }, result);
    }

    [HttpPut("{idRepuesto:int}")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar un repuesto")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> UpdateAsync([Range(1, int.MaxValue)] int idRepuesto, [FromBody] RepuestoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(idRepuesto, dto, cancellationToken);
        return StatusCode(result.Status, result);
    }

    [HttpGet("stock-bajo")]
    [EndpointSummary("Consultar repuestos con stock bajo")]
    [EndpointDescription("Devuelve los repuestos cuyo stock actual es menor al mínimo, con el faltante y la cantidad de proveedores. Sin coincidencias devuelve [].")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetStockBajoAsync(CancellationToken cancellationToken = default)
    {
        var result = await _service.GetStockBajoAsync(cancellationToken);
        return StatusCode(result.Status, result);
    }

    [HttpPost("{idRepuesto:int}/proveedores")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Asociar un proveedor a un repuesto")]
    [EndpointDescription("Recibe proveedor, precio ofrecido, plazo en días y descripción opcional. Devuelve 409 si ya existe la asociación.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> AddProveedorAsync(
        [Range(1, int.MaxValue)] int idRepuesto, [FromBody] RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddProveedorAsync(idRepuesto, dto, cancellationToken);
        return StatusCode(result.Status, result);
    }

    [HttpPut("{idRepuesto:int}/proveedores/{idProveedor:int}")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Actualizar las condiciones de un proveedor para un repuesto")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> UpdateProveedorAsync(
        [Range(1, int.MaxValue)] int idRepuesto, [Range(1, int.MaxValue)] int idProveedor,
        [FromBody] RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateProveedorAsync(idRepuesto, idProveedor, dto, cancellationToken);
        return StatusCode(result.Status, result);
    }
}
