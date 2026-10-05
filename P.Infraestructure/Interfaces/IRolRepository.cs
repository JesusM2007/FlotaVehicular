using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRolRepository : IRepository<Rol, int>
{
    new Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rol>> FindByNameAsync(string nombre, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
