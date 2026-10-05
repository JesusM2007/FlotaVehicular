using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestosUtilizadosRepository : IRepository<RepuestosUtilizados, int>
{
    new Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizados>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizados>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizados>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizados>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestosUtilizados>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
