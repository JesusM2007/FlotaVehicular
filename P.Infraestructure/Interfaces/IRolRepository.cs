using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRolRepository : IRepository<Rol, int>
{
    new Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default);
}
