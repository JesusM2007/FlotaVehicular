using Microsoft.Extensions.Logging;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ReporteService(IReporteRepository repository, ILogger<ReporteService> logger) : IReporteService
{
    public async Task<Result<ReporteHistorialActivoDto>> GetHistorialActivoAsync(int idActivo, DateOnly? fechaDesde,
        DateOnly? fechaHasta, int? idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var errores = new Dictionary<string, string[]>();
        if (idActivo <= 0) errores["IdActivo"] = ["El identificador debe ser mayor que cero."];
        if (fechaDesde > fechaHasta) errores["FechaHasta"] = ["La fecha final no puede ser anterior a la inicial."];
        if (errores.Count > 0)
            return Result<ReporteHistorialActivoDto>.Failure(400, "Bad Request", "Revise los filtros del reporte.", "VALIDACION", errores);

        var vehiculo = await repository.GetVehiculoAsync(idActivo, cancellationToken);
        if (vehiculo is null)
            return Result<ReporteHistorialActivoDto>.Failure(404, "Not Found", "No se encontró el vehículo.", "NO_ENCONTRADO");
        if (idUsuarioSolicitante.HasValue
            && !await repository.TieneAccesoAsync(idActivo, idUsuarioSolicitante.Value, cancellationToken))
        {
            logger.LogWarning("Usuario {IdUsuario} sin acceso al historial del vehículo {IdActivo}", idUsuarioSolicitante, idActivo);
            return Result<ReporteHistorialActivoDto>.Failure(403, "Forbidden", "No tiene órdenes relacionadas con este vehículo.", "ACCESO_DENEGADO");
        }

        var desde = fechaDesde?.ToDateTime(TimeOnly.MinValue);
        // Límite exclusivo para incluir el día final completo, sin desbordar DateOnly.MaxValue.
        var hasta = fechaHasta.HasValue && fechaHasta.Value != DateOnly.MaxValue
            ? fechaHasta.Value.AddDays(1).ToDateTime(TimeOnly.MinValue) : (DateTime?)null;
        var grupos = await repository.GetResumenPorTipoAsync(idActivo, desde, hasta, idUsuarioSolicitante, cancellationToken);
        var eventos = await repository.GetEventosAsync(idActivo, desde, hasta, idUsuarioSolicitante, cancellationToken);
        var reporte = new ReporteHistorialActivoDto
        {
            Vehiculo = vehiculo, FechaDesde = fechaDesde, FechaHasta = fechaHasta,
            Resumen = new ResumenHistorialActivoDto
            {
                TotalOrdenes = grupos.Sum(g => g.TotalOrdenes), OrdenesCompletadas = grupos.Sum(g => g.OrdenesCompletadas),
                OrdenesPorTipo = grupos
            },
            LineaTiempo = eventos.OrderBy(e => e.FechaEvento).ThenBy(e => e.TipoEvento, StringComparer.Ordinal)
                .ThenBy(e => e.IdHistorialEstadoActivo ?? e.IdOrdenMantenimiento).ToArray()
        };
        logger.LogInformation("Reporte B2 del vehículo {IdActivo}: {Ordenes} órdenes, {Eventos} eventos", idActivo,
            reporte.Resumen.TotalOrdenes, reporte.LineaTiempo.Count);
        return Result<ReporteHistorialActivoDto>.Success(reporte);
    }
}
