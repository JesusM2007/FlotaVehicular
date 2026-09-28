using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoPendienteOrdenRepository : IRepository<RepuestoPendienteOrden, int>
{
    new Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);
}
