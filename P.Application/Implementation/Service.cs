using P.Application.Interfaces;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public abstract class Service<TEntity, TKey> : IService<TEntity, TKey>
    where TEntity : class
{
    protected IRepository<TEntity, TKey> Repository { get; }

    protected Service(IRepository<TEntity, TKey> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        Repository = repository;
    }

    public virtual Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Repository.GetAllAsync(cancellationToken);
    }

    public virtual Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return Repository.GetByIdAsync(id, cancellationToken);
    }

    public virtual Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return Repository.AddAsync(entity, cancellationToken);
    }

    public virtual Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return Repository.UpdateAsync(entity, cancellationToken);
    }

    public virtual Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return Repository.DeleteAsync(id, cancellationToken);
    }
}
