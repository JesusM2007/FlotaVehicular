using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Interfaces;

public interface IReporteService
{
    Task<Result<DashboardDto>> GetDashboardAsync(DateOnly? fechaDesde, DateOnly? fechaHasta,
        CancellationToken cancellationToken = default);

    Task<Result<ReporteHistorialActivoDto>> GetHistorialActivoAsync(int idActivo, DateOnly? fechaDesde,
        DateOnly? fechaHasta, int? idUsuarioSolicitante, CancellationToken cancellationToken = default);
}
