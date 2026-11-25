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
public class MantenimientoPreventivoController(IActivoService service,
    ILogger<MantenimientoPreventivoController> logger) : ApiControllerBase<MantenimientoPreventivoController>(logger)
{
    /// <summary>Evalúa los vehículos operativos y en mantenimiento, incluyendo los que no tienen lecturas.</summary>
    [HttpPost("evaluar")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [EndpointSummary("Evaluar mantenimiento preventivo por kilometraje")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EvaluacionPreventivaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EvaluacionPreventivaDto>>>> EvaluarAsync(CancellationToken cancellationToken)
    {
        var response = await service.EvaluarPreventivoAsync(false, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta próximos y vencidos con las lecturas actuales, de mayor a menor porcentaje consumido.</summary>
    [HttpGet("alertas")]
    [EndpointSummary("Consultar alertas de mantenimiento preventivo")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<EvaluacionPreventivaDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<EvaluacionPreventivaDto>>>> GetAlertasAsync(CancellationToken cancellationToken)
    {
        var response = await service.EvaluarPreventivoAsync(true, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
