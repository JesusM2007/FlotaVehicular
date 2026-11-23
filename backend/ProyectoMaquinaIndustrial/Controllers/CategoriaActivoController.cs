using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/CategoriasActivo")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class CategoriaActivoController : ApiControllerBase<CategoriaActivoController>
{
    private readonly ICategoriaActivoService _service;

    public CategoriaActivoController(ICategoriaActivoService service, ILogger<CategoriaActivoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista las categorías de activos.</summary>
    /// <response code="200">Devuelve las categorías registradas.</response>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar categorias de activo")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta una categoría por identificador.</summary>
    /// <param name="id" example="2">Identificador de la categoría.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve el detalle de la categoría.</response>
    /// <response code="404">La categoría no existe.</response>
    [HttpGet("{id:int}", Name = "GetCategoriaActivoById")]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar detalle de una categoria")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista categorías ordenadas por nombre descendente.</summary>
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar categorias ordenadas por nombre descendente")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista categorías de forma paginada.</summary>
    /// <param name="pagination" example="{ &quot;pageNumber&quot;: 1, &quot;pageSize&quot;: 20 }">Página y tamaño solicitados.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Listar categorias con paginacion")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta las categorías registradas.</summary>
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Contar categorias de activo")]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca categorías por nombre.</summary>
    /// <param name="name" example="Motores">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaActivoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Buscar categorias por nombre")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaActivoListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Comprueba si existe una descripción.</summary>
    /// <param name="description" example="Equipo pesado">Descripción a comprobar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [EndpointSummary("Verificar si existe una descripcion")]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    // =====================================================================
    // ESCRITURAS (rubros D2, D7, D8)
    // =====================================================================
    /// <summary>Registra una categoría de activo.</summary>
    /// <param name="dto">Datos de la categoría.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <remarks>El nombre debe ser único.</remarks>
    /// <response code="201">Categoría registrada.</response>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar una categoria de activo")]
    [EndpointDescription("El nombre debe ser unico. Responde 409 si ya existe.")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> AddAsync([FromBody] CategoriaActivoCreateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.AddAsync(dto, cancellationToken);
        if (!response.IsSuccess)
            return StatusCode(response.Status, response);

        return CreatedAtRoute("GetCategoriaActivoById", new { id = response.Data!.IdCategoriaActivo }, response);
    }

    /// <summary>Actualiza una categoría de activo.</summary>
    /// <param name="id" example="2">Identificador de la categoría.</param>
    /// <param name="dto">Datos actualizados.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <remarks>El nombre debe continuar siendo único.</remarks>
    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<CategoriaActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar una categoria de activo")]
    [EndpointDescription("El nombre debe ser unico. Responde 409 si ya existe. 404 si no existe.")]
    public async Task<ActionResult<Result<CategoriaActivoDetailDto>>> UpdateAsync([FromRoute][Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, [FromBody] CategoriaActivoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _service.UpdateAsync(id, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Elimina una categoría de activo.</summary>
    /// <param name="id" example="2">Identificador de la categoría.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <remarks>No puede eliminarse si tiene activos asociados.</remarks>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Eliminar una categoria de activo")]
    [EndpointDescription("Responde 409 si tiene activos asociados. 404 si no existe.")]
    public async Task<ActionResult<Result<int>>> DeleteAsync([FromRoute][Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int id, CancellationToken cancellationToken = default)
    {
        var response = await _service.DeleteAsync(id, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
