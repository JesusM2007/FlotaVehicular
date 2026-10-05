using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRolService
{
    Task<IReadOnlyList<RolDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RolDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RolDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RolDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RolDto>> FindByNameAsync(string nombre, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Rol entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
