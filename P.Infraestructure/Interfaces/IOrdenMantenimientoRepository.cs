using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IOrdenMantenimientoRepository : IRepository<OrdenMantenimiento, int>
{
    new Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);
}
