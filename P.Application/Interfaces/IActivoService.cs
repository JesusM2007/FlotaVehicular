using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IActivoService
{
    Task<IReadOnlyList<ActivoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
