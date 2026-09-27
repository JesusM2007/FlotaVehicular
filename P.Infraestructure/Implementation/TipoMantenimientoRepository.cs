using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TipoMantenimientoRepository : Repository<TipoMantenimiento, int>, ITipoMantenimientoRepository
{
    public TipoMantenimientoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(TipoMantenimiento entity) => entity.IdTipoMantenimiento;

    protected override Expression<Func<TipoMantenimiento, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdTipoMantenimiento == id;
}
