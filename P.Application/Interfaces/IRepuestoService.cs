using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoService
{
    Task<IReadOnlyList<RepuestoListDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepuestoDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoListDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoListDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoListDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
