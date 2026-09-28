using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITipoMantenimientoRepository : IRepository<TipoMantenimiento, int>
{
    new Task<TipoMantenimiento> AddAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default);
}
