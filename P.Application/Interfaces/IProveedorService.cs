using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IProveedorService
{
    Task<IReadOnlyList<ProveedorDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProveedorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProveedorDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProveedorDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProveedorDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Proveedor> AddAsync(Proveedor entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Proveedor entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
