using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoService
{
    Task<IReadOnlyList<RepuestoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepuestoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
