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

    [HttpGet("stock-bajo")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RepuestoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Consultar repuestos con stock bajo el mínimo")]
    [EndpointDescription("Filtra StockActual < StockMinimo; el stock igual al mínimo no se considera bajo. Sin coincidencias devuelve 200 con una lista vacía.")]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetStockBajoAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetStockBajoAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status201Created)]
    [EndpointSummary("Registrar repuesto")]
    [EndpointDescription("El código debe ser único y los stocks no negativos. Responde 201 con Location al detalle.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> AddAsync([FromBody] RepuestoGuardarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetRepuestoById", new { idRepuesto = response.Data!.IdRepuesto }, response);
    }

    [HttpPut("{idRepuesto:int}")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [EndpointSummary("Actualizar repuesto")]
    [EndpointDescription("Actualiza datos y stocks, conservando proveedores y registros de órdenes. Responde 409 si el código pertenece a otro repuesto.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [FromBody] RepuestoGuardarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idRepuesto, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpDelete("{idRepuesto:int}")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Eliminar repuesto")]
    [EndpointDescription("Elimina el repuesto y sus vínculos con proveedores. Responde 409 si tiene usos o pendientes en órdenes. Conserva los proveedores.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost("{idRepuesto:int}/proveedores")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status201Created)]
    [EndpointSummary("Asociar proveedor a un repuesto")]
    [EndpointDescription("Registra precio ofrecido, plazo en días y descripción. Responde 409 si el vínculo ya existe y 404 si el repuesto o proveedor no existen.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> AsociarProveedorAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [FromBody] RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AsociarProveedorAsync(idRepuesto, dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetRepuestoById", new { idRepuesto }, response);
    }

    [HttpPut("{idRepuesto:int}/proveedores/{idProveedor:int}")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [EndpointSummary("Actualizar condiciones del proveedor para un repuesto")]
    [EndpointDescription("Actualiza solo precio, plazo y descripción del vínculo. No modifica las condiciones generales del proveedor ni otras asociaciones.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> ActualizarCondicionesAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor,
        [FromBody] RepuestoProveedorGuardarDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.ActualizarCondicionesAsync(idRepuesto, idProveedor, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idRepuesto:int}/proveedores/comparacion")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProveedorComparacionDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Comparar proveedores por precio y tiempo de entrega")]
    [EndpointDescription("Normaliza precio y plazo entre las ofertas; pondera 60 % precio y 40 % plazo. Menor puntaje (0 a 100) es mejor. Empata por precio, plazo e ID. No realiza compras ni modifica órdenes.")]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorComparacionDto>>>> CompararProveedoresAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.CompararProveedoresAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
