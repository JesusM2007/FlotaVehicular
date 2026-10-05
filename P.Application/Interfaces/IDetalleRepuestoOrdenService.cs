using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IDetalleRepuestoOrdenService
{
    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<DetalleRepuestoOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetByRepuestosUtilizadosAsync(int idRepuestosUtilizados, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
