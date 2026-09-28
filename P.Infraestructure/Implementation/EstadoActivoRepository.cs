using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EstadoActivoRepository : Repository<EstadoActivo, int>, IEstadoActivoRepository
{
    private readonly AppDbContext _context;

    public EstadoActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(EstadoActivo entity) => entity.IdEstadoActivo;

    protected override Expression<Func<EstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEstadoActivo == id;
}
