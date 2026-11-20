using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByLoginAsync(string login, CancellationToken cancellationToken = default);
    Task<string?> GetRoleNameAsync(int idRol, CancellationToken cancellationToken = default);
}
