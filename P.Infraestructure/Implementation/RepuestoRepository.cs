using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoRepository : Repository<Repuesto, int>, IRepuestoRepository
{
    public RepuestoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Repuesto entity) => entity.IdRepuesto;

    protected override Expression<Func<Repuesto, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuesto == id;
}
