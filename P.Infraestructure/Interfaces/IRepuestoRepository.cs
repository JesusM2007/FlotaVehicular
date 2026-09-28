using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoRepository : IRepository<Repuesto, int>
{
    new Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default);
}
