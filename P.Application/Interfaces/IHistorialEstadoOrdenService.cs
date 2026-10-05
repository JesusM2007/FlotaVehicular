using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoOrdenService
{
    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<HistorialEstadoOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
