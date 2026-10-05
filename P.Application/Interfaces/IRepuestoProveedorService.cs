using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoProveedorService
{
    Task<IReadOnlyList<RepuestoProveedorDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepuestoProveedorDto?> GetByIdAsync((int IdRepuesto, int IdProveedor) id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> FindByDescripcionAsync(string descripcion, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetByProveedorAsync(int idProveedor, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoProveedorDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<RepuestoProveedor> AddAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync((int IdRepuesto, int IdProveedor) id, CancellationToken cancellationToken = default);
}
