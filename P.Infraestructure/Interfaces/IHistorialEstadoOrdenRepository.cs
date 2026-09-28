using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IHistorialEstadoOrdenRepository : IRepository<HistorialEstadoOrden, int>
{
    new Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default);
}
