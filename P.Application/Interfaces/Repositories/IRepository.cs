namespace P.Application.Interfaces.Repositories;

/// <summary>
/// Operaciones de acceso a datos. Cada escritura guarda los cambios del contexto.
/// </summary>
public interface IRepository<TEntity, TKey> where TEntity : class
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza los campos de la entidad por su clave. Devuelve false si no existe.
    /// Las propiedades de navegacion se gestionan mediante sus propios repositorios.
    /// </summary>
    Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Devuelve false si no existe. Las restricciones de la base de datos se propagan.
    /// </summary>
    Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default);
}
