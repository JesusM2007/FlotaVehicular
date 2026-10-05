using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITecnicoRepository : IRepository<Tecnico, int>
{
    new Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
