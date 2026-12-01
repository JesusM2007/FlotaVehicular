using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/Activos")]
[ApiController]
[Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class ActivoController : ApiControllerBase<ActivoController>
{
    private readonly IActivoService _service;

    // El middleware JWT valida que sub sea un identificador positivo.
    private int? IdUsuarioSolicitante => User.IsInRole("Solicitante/Consulta")
        ? int.Parse(User.FindFirst("sub")!.Value) : null;

    public ActivoController(IActivoService service, ILogger<ActivoController> logger) : base(logger)
    {
        _service = service;
    }

    /// <summary>Lista todos los activos registrados.</summary>
    /// <response code="200">Devuelve los activos encontrados.</response>
    [EndpointSummary("Listar activos")]
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta el detalle de un activo por identificador.</summary>
    /// <param name="idActivo" example="12">Identificador del activo.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve el detalle del activo.</response>
    /// <response code="404">El activo no existe.</response>
    [EndpointSummary("Consultar detalle de activo")]
    [HttpGet("{idActivo:int}", Name = "GetActivoById")]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<ActivoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idActivo, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta el historial de estados de un activo.</summary>
    [HttpGet("{idActivo:int}/historial")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<HistorialEstadoActivoDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar historial de un activo")]
    [EndpointDescription("Devuelve los cambios de estado del vehículo de forma paginada. Solicitante/Consulta solo recibe los cambios vinculados con sus propias solicitudes.")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoActivoDto>>>> GetHistorialAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetHistorialAsync(
            idActivo, pageNumber, pageSize, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    [HttpPost("{idActivo:int}/lecturas")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<LecturaKilometrajeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Registrar lectura de kilometraje")]
    [EndpointDescription("Registra el kilometraje acumulado y la fecha de lectura. Si se omite la fecha, usa la de hoy en Costa Rica. El usuario se obtiene del token.")]
    public async Task<ActionResult<Result<LecturaKilometrajeDto>>> RegistrarLecturaAsync(
        [Range(1, int.MaxValue)] int idActivo, [FromBody] LecturaKilometrajeCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.RegistrarLecturaAsync(
            idActivo, dto, int.Parse(User.FindFirst("sub")!.Value), cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idActivo:int}/lecturas")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<LecturaKilometrajeDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar lecturas de kilometraje")]
    [EndpointDescription("Lista las lecturas del vehículo de la más reciente a la más antigua, con paginación.")]
    public async Task<ActionResult<Result<IReadOnlyList<LecturaKilometrajeDto>>>> GetLecturasAsync(
        [Range(1, int.MaxValue)] int idActivo, [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetLecturasAsync(idActivo, pageNumber, pageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista los activos ordenados por código descendente.</summary>
    /// <response code="200">Devuelve los activos ordenados.</response>
    [EndpointSummary("Listar activos en orden descendente")]
    [HttpGet("SortDesc")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Filtra por categoría y estado antes de contar y paginar activos.</summary>
    /// <param name="pagination" example="{ &quot;pageNumber&quot;: 1, &quot;pageSize&quot;: 20 }">Página y tamaño solicitado.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <param name="idCategoriaActivo">Identificador opcional de la categoría.</param>
    /// <param name="idEstadoActivo">Identificador opcional del estado.</param>
    /// <response code="200">Devuelve la página solicitada y el total con los filtros aplicados.</response>
    /// <response code="400">Los filtros o la paginación no son válidos.</response>
    [EndpointSummary("Listar activos con filtros y paginación")]
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetPaginationAsync(
        [FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default,
        [FromQuery] int? idCategoriaActivo = null, [FromQuery] int? idEstadoActivo = null)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken,
            IdUsuarioSolicitante, idCategoriaActivo, idEstadoActivo);
        return StatusCode(response.Status, response);
    }

    [HttpGet("categorias")]
    [EndpointSummary("Listar categorías de vehículos disponibles para el filtro")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<CategoriaFiltroActivoDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<CategoriaFiltroActivoDto>>>> GetCategoriasDisponiblesAsync(CancellationToken cancellationToken)
    {
        var response = await _service.GetCategoriasDisponiblesAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta los activos registrados.</summary>
    /// <response code="200">Devuelve la cantidad total.</response>
    [EndpointSummary("Contar activos")]
    [HttpGet("Count")]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca activos cuyo nombre coincide con el texto indicado.</summary>
    /// <param name="name" example="excavadora">Texto de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve coincidencias o una lista vacía.</response>
    [EndpointSummary("Buscar activos por nombre")]
    [HttpGet("{name}/Name")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> FindByNameAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(100, ErrorMessage = "El texto a buscar no puede superar 100 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El texto a buscar solo admite letras, números, espacios, punto y guion.")]
        string name, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByNameAsync(name, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Comprueba si existe un activo con la descripción indicada.</summary>
    /// <param name="description" example="movimiento de tierra">Descripción a comprobar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve verdadero si existe.</response>
    [EndpointSummary("Comprobar si existe activo por descripción")]
    [HttpGet("{description}/exists")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<bool>>> ExistsByDescriptionAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string description, CancellationToken cancellationToken = default)
    {
        var response = await _service.ExistsByDescriptionAsync(description, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista activos de una categoría.</summary>
    /// <param name="idCategoriaActivo" example="2">Identificador de la categoría.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve coincidencias o una lista vacía.</response>
    [EndpointSummary("Filtrar activos por categoría de activo")]
    [HttpGet("by-categoria-activo/{idCategoriaActivo:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetByCategoriaActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista activos por estado administrativo.</summary>
    /// <param name="idEstadoActivo" example="1">Identificador del estado.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve coincidencias o una lista vacía.</response>
    [EndpointSummary("Filtrar activos por estado de activo")]
    [HttpGet("by-estado-activo/{idEstadoActivo:int}")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetByEstadoActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista activos cuyo costo supera el valor indicado.</summary>
    /// <param name="price" example="100000">Costo mínimo de referencia.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="200">Devuelve coincidencias o una lista vacía.</response>
    [EndpointSummary("Filtrar activos por costo mínimo")]
    [HttpGet("{price:decimal}/PriceHigher")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetPriceAsync([Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo o tarifa no puede ser negativo.")] decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPriceAsync(price, cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    /// <summary>Obtiene los diez activos de mayor costo.</summary>
    /// <response code="200">Devuelve los activos ordenados por costo.</response>
    [EndpointSummary("Listar los diez activos de mayor costo")]
    [HttpGet("TopPrice")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ActivoListDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken, IdUsuarioSolicitante);
        return StatusCode(response.Status, response);
    }

    // =====================================================================
    // REGISTRAR / ACTUALIZAR / DAR DE BAJA (baja logica)
    // =====================================================================
    /// <summary>Registra un activo en estado Operativo.</summary>
    /// <remarks>El código debe ser único. La imagen se carga en una operación separada y admite hasta 2 MB.</remarks>
    /// <response code="201">Activo registrado correctamente.</response>
    /// <response code="400">Los datos enviados no son válidos.</response>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar activo")]
    [EndpointDescription("Crea un activo en estado \"Operativo\". Responde 409 si el código ya existe y 404 si la categoría no existe.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> CrearAsync([FromBody] ActivoCreateDto activo, CancellationToken cancellationToken = default)
    {
        var response = await _service.CrearAsync(activo, cancellationToken);

        if (!response.IsSuccess)
            return StatusCode(response.Status, response);

        // 201 Created + encabezado Location: /api/Activos/{id}
        return CreatedAtRoute("GetActivoById", new { idActivo = response.Data!.IdActivo }, response);
    }

    /// <summary>Actualiza los datos de un activo existente.</summary>
    /// <remarks>El código debe seguir siendo único; el estado y la imagen no cambian en esta operación.</remarks>
    /// <response code="200">Activo actualizado correctamente.</response>
    [HttpPut("{idActivo:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar activo")]
    [EndpointDescription("Reemplaza los datos del activo. No cambia el estado ni permite editar uno dado de baja. Responde 409 si el código pertenece a otro activo.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> ActualizarAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, [FromBody] ActivoCreateDto activo, CancellationToken cancellationToken = default)
    {
        var response = await _service.ActualizarAsync(idActivo, activo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Da de baja lógicamente un activo.</summary>
    /// <remarks>La operación se rechaza si existen órdenes asociadas, incluso cerradas.</remarks>
    /// <response code="200">Activo dado de baja.</response>
    [HttpDelete("{idActivo:int}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Dar de baja un activo")]
    [EndpointDescription("Baja lógica: marca Eliminado, registra FechaBaja y pasa el estado a Dado de Baja. Responde 409 si tiene órdenes asociadas, incluso cerradas.")]
    public async Task<ActionResult<Result<bool>>> DarDeBajaAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.DarDeBajaAsync(idActivo, int.Parse(User.FindFirst("sub")!.Value), cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cambia el estado administrativo del activo.</summary>
    /// <remarks>Solo permite estados autorizados y puede forzar el estado Fuera de Servicio o Dado de Baja.</remarks>
    /// <response code="200">Estado actualizado correctamente.</response>
    [HttpPut("{idActivo:int}/estado")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Cambiar el estado administrativo del activo")]
    [EndpointDescription("Permite Fuera de Servicio o Dado de Baja. Responde 409 si hay órdenes abiertas. Conserva el activo visible; la baja lógica se solicita por DELETE.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> CambiarEstadoAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo,
        [FromBody] ActivoEstadoUpdateDto estado, CancellationToken cancellationToken = default)
    {
        var response = await _service.CambiarEstadoAsync(idActivo, estado, int.Parse(User.FindFirst("sub")!.Value), cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Carga o reemplaza la imagen del activo.</summary>
    /// <remarks>Solo admite JPG, JPEG, PNG o WEBP y un tamaño máximo de 2 MB.</remarks>
    /// <response code="200">Devuelve la URL pública de la imagen.</response>
    [HttpPost("{idActivo:int}/image")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Cargar o reemplazar la imagen del activo")]
    [EndpointDescription("Campo file: JPG, JPEG, PNG o WEBP, hasta 2 MB. Devuelve la URL pública y reemplaza el archivo anterior.")]
    public async Task<ActionResult<Result<string>>> UploadImageAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo,
        [Required(ErrorMessage = "Debe adjuntar la imagen.")] IFormFile file, CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();
        var response = await _service.UploadImageAsync(idActivo, stream, file.FileName, file.Length, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
