using P.Domain.Entities;

namespace P.Application.Interfaces.Repositories;

public interface IProveedorRepository : IRepository<Proveedor, int>
{
    new Task<Proveedor> AddAsync(Proveedor entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Proveedor>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Proveedor>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Proveedor>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    new Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
