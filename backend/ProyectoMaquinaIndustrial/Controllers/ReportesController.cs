using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace ProyectoMaquinaIndustrial.Controllers;

[ApiController]
[Route("api/Reportes")]
[Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
[Produces("application/json")]
public class ReportesController(IReporteService service, ILogger<ReportesController> logger)
    : ApiControllerBase<ReportesController>(logger)
{
    /// <summary>Historial completo del vehículo. Para órdenes, el período utiliza FechaSolicitud;
    /// para cambios de estado, FechaCambio. Las fechas incluyen ambos días completos.
    /// El Solicitante solo accede a sus órdenes y a los cambios vinculados con ellas.
    /// FechaRegistro es null porque el modelo no la almacena.</summary>
    [HttpGet("activos/{idActivo}/historial")]
    [EndpointSummary("B2: reporte de historial de un vehículo")]
    [ProducesResponseType(typeof(Result<ReporteHistorialActivoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<ReporteHistorialActivoDto>>> GetHistorialActivoAsync(
        [Range(1, int.MaxValue)] int idActivo, [FromQuery] DateOnly? fechaDesde,
        [FromQuery] DateOnly? fechaHasta, CancellationToken cancellationToken)
    {
        var idUsuario = User.IsInRole("Solicitante/Consulta") ? int.Parse(User.FindFirst("sub")!.Value) : (int?)null;
        var response = await service.GetHistorialActivoAsync(idActivo, fechaDesde, fechaHasta, idUsuario, cancellationToken);
        return StatusCode(response.Status, response);
    }
}
