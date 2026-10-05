using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITecnicoService
{
    Task<IReadOnlyList<TecnicoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TecnicoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
