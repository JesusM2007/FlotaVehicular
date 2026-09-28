using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoPendienteOrdenRepository : Repository<RepuestoPendienteOrden, int>, IRepuestoPendienteOrdenRepository
{
    private readonly AppDbContext _context;

    public RepuestoPendienteOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(RepuestoPendienteOrden entity) => entity.IdRepuestoPendienteOrden;

    protected override Expression<Func<RepuestoPendienteOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestoPendienteOrden == id;
}
