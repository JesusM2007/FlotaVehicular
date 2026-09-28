using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EstadoOrdenRepository : Repository<EstadoOrden, int>, IEstadoOrdenRepository
{
    private readonly AppDbContext _context;

    public EstadoOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(EstadoOrden entity) => entity.IdEstadoOrden;

    protected override Expression<Func<EstadoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEstadoOrden == id;
}
