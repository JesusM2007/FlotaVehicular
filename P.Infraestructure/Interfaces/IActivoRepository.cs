using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IActivoRepository : IRepository<Activo, int>
{
    new Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
