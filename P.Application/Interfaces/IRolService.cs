using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRolService : IService<Rol, int>
{
    new Task<IReadOnlyList<Rol>> GetAllAsync(CancellationToken cancellationToken = default);
}
