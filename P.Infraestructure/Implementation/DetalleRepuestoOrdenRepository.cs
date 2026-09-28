using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class DetalleRepuestoOrdenRepository : Repository<DetalleRepuestoOrden, int>, IDetalleRepuestoOrdenRepository
{
    private readonly AppDbContext _context;

    public DetalleRepuestoOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(DetalleRepuestoOrden entity) => entity.IdDetalleRepuestoOrden;

    protected override Expression<Func<DetalleRepuestoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdDetalleRepuestoOrden == id;
}
