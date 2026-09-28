using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ActivoRepository : Repository<Activo, int>, IActivoRepository
{
    private readonly AppDbContext _context;

    public ActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Activo entity) => entity.IdActivo;

    protected override Expression<Func<Activo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdActivo == id;
}
