using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestosUtilizadosService
{
    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepuestosUtilizadosDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizadosDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
