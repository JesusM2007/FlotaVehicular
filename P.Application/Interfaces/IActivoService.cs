using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IActivoService
{
    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
