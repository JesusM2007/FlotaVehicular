using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ICategoriaActivoService
{
    Task<IReadOnlyList<CategoriaActivoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CategoriaActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaActivoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(CategoriaActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
