using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TipoMantenimientoRepository : Repository<TipoMantenimiento, int>, ITipoMantenimientoRepository
{
    private readonly AppDbContext _context;

    public TipoMantenimientoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<TipoMantenimiento> AddAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(TipoMantenimiento entity) => entity.IdTipoMantenimiento;

    protected override Expression<Func<TipoMantenimiento, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdTipoMantenimiento == id;
}
