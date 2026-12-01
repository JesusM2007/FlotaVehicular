using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Controllers;

[ApiController]
[Route("api/MantenimientoPreventivo")]
[Authorize(Policy = AuthorizationPolicies.FleetManagers)]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class MantenimientoPreventivoController(IActivoService service, IOrdenMantenimientoService ordenes,
    ILogger<MantenimientoPreventivoController> logger) : ApiControllerBase<MantenimientoPreventivoController>(logger)
{
    /// <summary>Genera una preventiva Solicitada para un vehículo próximo o vencido.</summary>
    [HttpPost("{idActivo:int}/ordenes")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [EndpointSummary("Generar orden preventiva sin duplicados")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> GenerarAsync(
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)] int idActivo,
        [FromBody] OrdenPreventivaCreateDto dto, CancellationToken cancellationToken)
    {
        var response = await ordenes.GenerarPreventivaAsync(idActivo, dto, int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Evalúa los vehículos operativos y en mantenimiento y devuelve los próximos y vencidos, de mayor a menor porcentaje consumido.</summary>
    [HttpPost("evaluar")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [EndpointSummary("Evaluar mantenimiento preventivo por kilometraje")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EvaluacionPreventivaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EvaluacionPreventivaDto>>>> EvaluarAsync(CancellationToken cancellationToken)
    {
        var response = await service.EvaluarPreventivoAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta próximos y vencidos con las lecturas actuales, de mayor a menor porcentaje consumido.</summary>
    [HttpGet("alertas")]
    [EndpointSummary("Consultar alertas de mantenimiento preventivo")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EvaluacionPreventivaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EvaluacionPreventivaDto>>>> GetAlertasAsync(CancellationToken cancellationToken)
    {
        var response = await service.EvaluarPreventivoAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }
}
