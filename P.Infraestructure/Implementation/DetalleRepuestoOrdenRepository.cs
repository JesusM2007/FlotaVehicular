using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class DetalleRepuestoOrdenRepository : Repository<DetalleRepuestoOrden, int>, IDetalleRepuestoOrdenRepository
{
    public DetalleRepuestoOrdenRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(DetalleRepuestoOrden entity) => entity.IdDetalleRepuestoOrden;

    protected override Expression<Func<DetalleRepuestoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdDetalleRepuestoOrden == id;
}
