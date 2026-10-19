using System.ComponentModel.DataAnnotations;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActivoController : ApiControllerBase<ActivoController>
{
    private readonly IActivoService _service;

    public ActivoController(IActivoService service, ILogger<ActivoController> logger) : base(logger)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{idActivo:int}", Name = "GetActivoById")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByIdAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("SortDesc")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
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
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> FindByNameAsync([Required(ErrorMessage = "Debe indicar el texto a buscar.")] string name, CancellationToken cancellationToken = default)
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

    [HttpGet("by-categoria-activo/{idCategoriaActivo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetByCategoriaActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("by-estado-activo/{idEstadoActivo:int}")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetByEstadoActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{price:decimal}/PriceHigher")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetPriceAsync([Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo o tarifa no puede ser negativo.")] decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPriceAsync(price, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpGet("TopPrice")]
    public async Task<ActionResult<Result<IReadOnlyList<ActivoListDto>>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTop10PriceAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    // =====================================================================
    // REGISTRAR / ACTUALIZAR / DAR DE BAJA (baja logica)
    // =====================================================================
    [HttpPost]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Registrar activo")]
    [EndpointDescription("Crea un activo en estado \"Operativo\". Responde 409 si el código ya existe y 404 si la categoría no existe.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> CrearAsync([FromBody] ActivoGuardarDto activo, CancellationToken cancellationToken = default)
    {
        var response = await _service.CrearAsync(activo, cancellationToken);

        if (!response.IsSuccess)
            return StatusCode(response.Status, response);

        // 201 Created + encabezado Location: /api/Activo/{id}
        return CreatedAtRoute("GetActivoById", new { idActivo = response.Data!.IdActivo }, response);
    }

    [HttpPut("{idActivo:int}")]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Actualizar activo")]
    [EndpointDescription("Reemplaza los datos del activo. No cambia el estado ni permite editar uno dado de baja. Responde 409 si el código pertenece a otro activo.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> ActualizarAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, [FromBody] ActivoGuardarDto activo, CancellationToken cancellationToken = default)
    {
        var response = await _service.ActualizarAsync(idActivo, activo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpDelete("{idActivo:int}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Dar de baja un activo")]
    [EndpointDescription("Baja lógica: marca Eliminado, registra FechaBaja y pasa el estado a Dado de Baja. Responde 409 si tiene órdenes asociadas, incluso cerradas.")]
    public async Task<ActionResult<Result<bool>>> DarDeBajaAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.DarDeBajaAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPut("{idActivo:int}/estado")]
    [ProducesResponseType(typeof(Result<ActivoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Cambiar el estado administrativo del activo")]
    [EndpointDescription("Permite Fuera de Servicio o Dado de Baja. Responde 409 si hay órdenes abiertas. Conserva el activo visible; la baja lógica se solicita por DELETE.")]
    public async Task<ActionResult<Result<ActivoDetailDto>>> CambiarEstadoAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo,
        [FromBody] ActivoEstadoUpdateDto estado, CancellationToken cancellationToken = default)
    {
        var response = await _service.CambiarEstadoAsync(idActivo, estado, cancellationToken);
        return StatusCode(response.Status, response);
    }

    [HttpPost("{idActivo:int}/image")]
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
