using P.Domain.Entities;

namespace P.Application.Interfaces.Repositories;

public interface IEstadoActivoRepository : IRepository<EstadoActivo, int>
{
    new Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default);
}
