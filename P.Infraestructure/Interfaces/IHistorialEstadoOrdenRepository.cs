using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IHistorialEstadoOrdenRepository : IRepository<HistorialEstadoOrden, int>
{
    new Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
}
