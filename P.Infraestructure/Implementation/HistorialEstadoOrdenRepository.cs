using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoOrdenRepository : Repository<HistorialEstadoOrden, int>, IHistorialEstadoOrdenRepository
{
    private readonly AppDbContext _context;

    public HistorialEstadoOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(HistorialEstadoOrden entity) => entity.IdHistorialEstadoOrden;

    protected override Expression<Func<HistorialEstadoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoOrden == id;
}
