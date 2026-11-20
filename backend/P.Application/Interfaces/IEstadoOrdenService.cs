using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEstadoOrdenService
{
    Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<EstadoOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoOrdenDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(EstadoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
