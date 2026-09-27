using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class UsuarioRepository : Repository<Usuario, int>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Usuario entity) => entity.IdUsuario;

    protected override Expression<Func<Usuario, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdUsuario == id;
}
