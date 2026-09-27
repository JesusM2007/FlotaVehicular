using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoPendienteOrdenRepository : Repository<RepuestoPendienteOrden, int>, IRepuestoPendienteOrdenRepository
{
    public RepuestoPendienteOrdenRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(RepuestoPendienteOrden entity) => entity.IdRepuestoPendienteOrden;

    protected override Expression<Func<RepuestoPendienteOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestoPendienteOrden == id;
}
