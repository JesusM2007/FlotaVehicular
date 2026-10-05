using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ICategoriaActivoRepository : IRepository<CategoriaActivo, int>
{
    new Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);
}
