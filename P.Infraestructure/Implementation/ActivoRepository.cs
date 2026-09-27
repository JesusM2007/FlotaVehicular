using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ActivoRepository : Repository<Activo, int>, IActivoRepository
{
    public ActivoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Activo entity) => entity.IdActivo;

    protected override Expression<Func<Activo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdActivo == id;
}
