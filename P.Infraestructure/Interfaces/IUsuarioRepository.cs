using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario, int>
{
    new Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> FindByLoginAsync(string login, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> GetActivosAsync(CancellationToken cancellationToken = default);

    Task<Usuario?> GetByIdWithRolAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default);
}
