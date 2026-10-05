using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RolRepository : Repository<Rol, int>, IRolRepository
{
    private readonly AppDbContext _context;

    public RolRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<IReadOnlyList<Rol>> FindByNameAsync(string nombre, CancellationToken cancellationToken = default)
    {
        return await _context.Rol
            .AsNoTracking()
            .Where(r => r.Nombre.Contains(nombre))
            .OrderBy(r => r.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Rol.CountAsync(cancellationToken);
    }

    protected override int GetKey(Rol entity) => entity.IdRol;

    protected override Expression<Func<Rol, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRol == id;
}
