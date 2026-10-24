using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Infraestructure.Data;
using P.Application.Interfaces.Repositories;

namespace P.Infraestructure.Implementation;

public abstract class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<TEntity> _entities;

    protected Repository(AppDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
        _entities = context.Set<TEntity>();
    }

    protected virtual IQueryable<TEntity> ReadQuery => _entities.AsNoTracking();

    protected abstract TKey GetKey(TEntity entity);

    protected abstract Expression<Func<TEntity, bool>> CreateKeyPredicate(TKey id);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await ReadQuery.ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await ReadQuery
            .SingleOrDefaultAsync(CreateKeyPredicate(id), cancellationToken);
    }

    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        // Inserta solo esta entidad; las relaciones se establecen mediante sus FK.
        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        var existing = await _entities.SingleOrDefaultAsync(
            CreateKeyPredicate(GetKey(entity)), cancellationToken);

        if (existing is null)
        {
            return false;
        }

        // Copia los campos sin adjuntar ni modificar el grafo de navegaciones recibido.
        _context.Entry(existing).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var existing = await _entities.SingleOrDefaultAsync(CreateKeyPredicate(id), cancellationToken);

        if (existing is null)
        {
            return false;
        }

        _entities.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
