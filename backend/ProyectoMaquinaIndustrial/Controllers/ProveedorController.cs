using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Proveedores")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class ProveedorController : ApiControllerBase<ProveedorController>
{
    private readonly IProveedorService _service;

    public ProveedorController(IProveedorService service, ILogger<ProveedorController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista los proveedores registrados.</summary>
    [EndpointSummary("Listar proveedores")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProveedorListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un proveedor por identificador.</summary>
    /// <param name="idProveedor" example="5">Identificador del proveedor.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Consultar detalle de proveedor")]
    [HttpGet("{idProveedor:int}", Name = "GetProveedorById")]
    [ProducesResponseType(typeof(Result<ProveedorListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idProveedor, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista proveedores en orden descendente.</summary>
    [EndpointSummary("Listar proveedores en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProveedorListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista proveedores de forma paginada.</summary>
    [EndpointSummary("Listar proveedores con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProveedorListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los proveedores.</summary>
    [EndpointSummary("Contar proveedores")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca proveedores por nombre.</summary>
    /// <param name="name" example="Maquinarias Andinas">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Buscar proveedores por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProveedorListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ProveedorListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Registra un proveedor.</summary>
    /// <remarks>El nombre y los datos fiscales deben ser únicos.</remarks>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<ProveedorDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar proveedor")]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> AddAsync([FromBody] ProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetProveedorById", new { idProveedor = response.Data!.IdProveedor }, response);
    }

    /// <summary>Actualiza un proveedor existente.</summary>
    [HttpPut("{idProveedor:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<ProveedorDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar proveedor")]
    [EndpointDescription("Actualiza sus datos y condiciones generales; conserva los precios y plazos particulares de cada repuesto.")]
    public async Task<ActionResult<Result<ProveedorDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor,
        [FromBody] ProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idProveedor, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Elimina un proveedor y sus vínculos comerciales.</summary>
    [HttpDelete("{idProveedor:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar proveedor")]
    [EndpointDescription("Elimina al proveedor y sus vínculos comerciales, conservando los repuestos.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idProveedor, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
