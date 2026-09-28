using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IUsuarioService : IService<Usuario, int>
{
    new Task<IReadOnlyList<Usuario>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
