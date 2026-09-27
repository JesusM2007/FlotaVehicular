using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RolRepository : Repository<Rol, int>, IRolRepository
{
    public RolRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Rol entity) => entity.IdRol;

    protected override Expression<Func<Rol, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRol == id;
}
