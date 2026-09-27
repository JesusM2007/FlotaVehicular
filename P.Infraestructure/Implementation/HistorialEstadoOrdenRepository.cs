using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoOrdenRepository : Repository<HistorialEstadoOrden, int>, IHistorialEstadoOrdenRepository
{
    public HistorialEstadoOrdenRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(HistorialEstadoOrden entity) => entity.IdHistorialEstadoOrden;

    protected override Expression<Func<HistorialEstadoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoOrden == id;
}
