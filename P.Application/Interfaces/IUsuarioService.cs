using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IUsuarioService
{
    Task<IReadOnlyList<UsuarioDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UsuarioDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> FindByLoginAsync(string login, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioDto>> GetActivosAsync(CancellationToken cancellationToken = default);

    Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
