using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Repuestos")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class RepuestoController : ApiControllerBase<RepuestoController>
{
    private readonly IRepuestoService _service;

    public RepuestoController(IRepuestoService service, ILogger<RepuestoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista los repuestos registrados.</summary>
    [EndpointSummary("Listar repuestos")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RepuestoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta un repuesto por identificador.</summary>
    /// <param name="idRepuesto" example="10">Identificador del repuesto.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Consultar detalle de repuesto")]
    [HttpGet("{idRepuesto:int}", Name = "GetRepuestoById")]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista repuestos ordenados descendentemente.</summary>
    [EndpointSummary("Listar repuestos en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RepuestoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista repuestos de forma paginada.</summary>
    [EndpointSummary("Listar repuestos con paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [EndpointDescription("Con stockBajo=true, cuenta y pagina únicamente los repuestos cuya existencia es menor al mínimo.")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RepuestoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> GetPaginationAsync(
        [FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default, [FromQuery] bool stockBajo = false)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken, stockBajo);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los repuestos.</summary>
    [EndpointSummary("Contar repuestos")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca repuestos por nombre.</summary>
    /// <param name="name" example="Filtro hidráulico">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [EndpointSummary("Buscar repuestos por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<RepuestoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<RepuestoListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Comprueba si existe una descripción de repuesto.</summary>
    [EndpointSummary("Comprobar si existe repuesto por descripción")]
    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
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

    /// <summary>Registra un repuesto.</summary>
    /// <remarks>El código debe ser único y los stocks no pueden ser negativos.</remarks>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar repuesto")]
    [EndpointDescription("El código debe ser único y los stocks no negativos. Responde 201 con Location al detalle.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> AddAsync([FromBody] RepuestoCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess) return StatusCode(response.Status, response);
        return CreatedAtRoute("GetRepuestoById", new { idRepuesto = response.Data!.IdRepuesto }, response);
    }

    /// <summary>Actualiza un repuesto existente.</summary>
    [HttpPut("{idRepuesto:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar repuesto")]
    [EndpointDescription("Actualiza datos y stocks, conservando proveedores y registros de órdenes. Responde 409 si el código pertenece a otro repuesto.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> UpdateAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [FromBody] RepuestoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(idRepuesto, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Registra una entrada de stock de un repuesto.</summary>
    [HttpPost("{idRepuesto:int}/entrada-stock")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar entrada de stock")]
    [EndpointDescription("Solo Administrador. Suma una cantidad positiva de hasta dos decimales al stock actual de forma atómica. Devuelve el detalle actualizado; responde 409 si se supera el límite de decimal(18,2).")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> RegistrarEntradaStockAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [FromBody] RepuestoEntradaStockDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.RegistrarEntradaStockAsync(idRepuesto, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Elimina un repuesto.</summary>
    [HttpDelete("{idRepuesto:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar repuesto")]
    [EndpointDescription("Elimina el repuesto y sus vínculos con proveedores. Responde 409 si tiene usos o pendientes en órdenes. Conserva los proveedores.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(idRepuesto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Asocia un proveedor a un repuesto.</summary>
    /// <remarks>La asociación entre repuesto y proveedor debe ser única.</remarks>
    [HttpPost("{idRepuesto:int}/proveedores")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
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

    /// <summary>Actualiza las condiciones de un proveedor para un repuesto.</summary>
    [HttpPut("{idRepuesto:int}/proveedores/{idProveedor:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<RepuestoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Actualizar condiciones del proveedor para un repuesto")]
    [EndpointDescription("Actualiza solo precio, plazo y descripción del vínculo. No modifica las condiciones generales del proveedor ni otras asociaciones.")]
    public async Task<ActionResult<Result<RepuestoDetailDto>>> ActualizarCondicionesAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idRepuesto,
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idProveedor,
        [FromBody] RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.ActualizarCondicionesAsync(idRepuesto, idProveedor, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Compara las ofertas de proveedores para un repuesto.</summary>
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
