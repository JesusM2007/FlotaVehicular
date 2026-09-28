using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IEstadoOrdenRepository : IRepository<EstadoOrden, int>
{
    new Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default);
}
