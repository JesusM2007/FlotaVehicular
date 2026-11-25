using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByLoginAsync(string login, CancellationToken cancellationToken = default);
    Task<string?> GetRoleNameAsync(int idRol, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Rol>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Usuario>> GetAllAsync(int? idRol = null, bool? activo = null, CancellationToken cancellationToken = default);
    Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> LoginExisteAsync(string login, int? excluirId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<int, bool>> GetActividadAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
    Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default);
    Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken cancellationToken = default);
    Task ActualizarUltimoAccesoAsync(int id, DateTime fecha, CancellationToken cancellationToken = default);
}
