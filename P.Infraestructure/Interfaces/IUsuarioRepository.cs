using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario, int>
{
    new Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default);
}
