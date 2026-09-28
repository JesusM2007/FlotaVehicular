using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IEstadoActivoRepository : IRepository<EstadoActivo, int>
{
    new Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default);
}
