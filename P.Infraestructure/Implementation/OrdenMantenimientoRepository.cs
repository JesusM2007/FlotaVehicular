using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class OrdenMantenimientoRepository : Repository<OrdenMantenimiento, int>, IOrdenMantenimientoRepository
{
    public OrdenMantenimientoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(OrdenMantenimiento entity) => entity.IdOrdenMantenimiento;

    protected override Expression<Func<OrdenMantenimiento, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdOrdenMantenimiento == id;
}
