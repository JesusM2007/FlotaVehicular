using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEstadoActivoService
{
    Task<Result<IReadOnlyList<EstadoActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<EstadoActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EstadoActivoDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(EstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
