using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoActivoRepository : Repository<HistorialEstadoActivo, int>, IHistorialEstadoActivoRepository
{
    private readonly AppDbContext _context;

    public HistorialEstadoActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(HistorialEstadoActivo entity) => entity.IdHistorialEstadoActivo;

    protected override Expression<Func<HistorialEstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoActivo == id;
}
