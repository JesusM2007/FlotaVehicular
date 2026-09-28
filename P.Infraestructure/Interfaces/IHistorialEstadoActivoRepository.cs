using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IHistorialEstadoActivoRepository : IRepository<HistorialEstadoActivo, int>
{
    new Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);
}
