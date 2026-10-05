using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IDetalleRepuestoOrdenRepository : IRepository<DetalleRepuestoOrden, int>
{
    new Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetByRepuestosUtilizadosAsync(int idRepuestosUtilizados, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrden>> GetTop10PriceAsync(CancellationToken cancellationToken = default);
}
