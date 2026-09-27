using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EstadoOrdenRepository : Repository<EstadoOrden, int>, IEstadoOrdenRepository
{
    public EstadoOrdenRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(EstadoOrden entity) => entity.IdEstadoOrden;

    protected override Expression<Func<EstadoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEstadoOrden == id;
}
