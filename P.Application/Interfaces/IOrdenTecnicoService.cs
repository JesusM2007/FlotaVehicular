using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenTecnicoService
{
    Task<IReadOnlyList<OrdenTecnicoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrdenTecnicoDto?> GetByIdAsync((int IdOrdenMantenimiento, int IdTecnico) id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnicoDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<OrdenTecnico> AddAsync(OrdenTecnico entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(OrdenTecnico entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync((int IdOrdenMantenimiento, int IdTecnico) id, CancellationToken cancellationToken = default);
}
