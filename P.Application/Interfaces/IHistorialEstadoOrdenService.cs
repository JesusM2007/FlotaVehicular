using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoOrdenService
{
    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<HistorialEstadoOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
