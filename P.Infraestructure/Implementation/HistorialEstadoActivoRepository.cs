using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoActivoRepository : Repository<HistorialEstadoActivo, int>, IHistorialEstadoActivoRepository
{
    public HistorialEstadoActivoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(HistorialEstadoActivo entity) => entity.IdHistorialEstadoActivo;

    protected override Expression<Func<HistorialEstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoActivo == id;
}
