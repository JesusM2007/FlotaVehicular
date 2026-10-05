using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEstadoActivoService
{
    Task<IReadOnlyList<EstadoActivoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EstadoActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoActivoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(EstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
