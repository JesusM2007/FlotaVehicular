using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IDetalleRepuestoOrdenService : IService<DetalleRepuestoOrden, int>
{
    new Task<IReadOnlyList<DetalleRepuestoOrden>> GetAllAsync(CancellationToken cancellationToken = default);
}
