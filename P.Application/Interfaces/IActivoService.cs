using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IActivoService
{
    Task<IReadOnlyList<ActivoListDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ActivoDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActivoListDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
