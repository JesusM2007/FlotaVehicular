using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoRepository : IRepository<Repuesto, int>
{
    new Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> GetStockBajoAsync(CancellationToken cancellationToken = default);
    Task<bool> CodigoExistsAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ProveedorExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> CountProveedoresByRepuestoAsync(int[] ids, CancellationToken cancellationToken = default);
    Task<RepuestoProveedor?> GetProveedorAsync(int idRepuesto, int idProveedor, CancellationToken cancellationToken = default);
    Task AddProveedorAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
