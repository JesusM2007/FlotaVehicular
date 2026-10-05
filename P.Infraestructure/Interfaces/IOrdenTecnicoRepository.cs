using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IOrdenTecnicoRepository : IRepository<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>
{
    new Task<OrdenTecnico> AddAsync(OrdenTecnico entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
