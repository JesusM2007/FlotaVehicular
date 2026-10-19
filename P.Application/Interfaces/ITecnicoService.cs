using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITecnicoService
{
    Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
