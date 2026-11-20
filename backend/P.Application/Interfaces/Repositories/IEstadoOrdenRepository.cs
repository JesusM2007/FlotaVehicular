using P.Domain.Entities;

namespace P.Application.Interfaces.Repositories;

public interface IEstadoOrdenRepository : IRepository<EstadoOrden, int>
{
    new Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoOrden>> FindByNameAsync(string name, CancellationToken cancellationToken = default);
}
