using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IOrdenMantenimientoRepository : IRepository<OrdenMantenimiento, int>
{
    new Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
