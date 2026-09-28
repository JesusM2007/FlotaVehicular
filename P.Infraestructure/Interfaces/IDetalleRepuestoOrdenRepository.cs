using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IDetalleRepuestoOrdenRepository : IRepository<DetalleRepuestoOrden, int>
{
    new Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default);
}
