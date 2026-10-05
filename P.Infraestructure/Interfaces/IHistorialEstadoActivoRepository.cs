using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IHistorialEstadoActivoRepository : IRepository<HistorialEstadoActivo, int>
{
    new Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
}
