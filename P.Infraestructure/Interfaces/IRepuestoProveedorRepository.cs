using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoProveedorRepository : IRepository<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>
{
    new Task<RepuestoProveedor> AddAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> FindByDescripcionAsync(string descripcion, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetByProveedorAsync(int idProveedor, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedor>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
