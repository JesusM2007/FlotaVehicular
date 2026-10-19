using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

/// <summary>
/// Repositorio standalone para CategoriaActivo. No hereda de IRepository.
/// El alcance del Avance 1 no incluye consultas complejas: solo lo que el modulo necesita.
/// </summary>
public interface ICategoriaActivoRepository
{
    // Lecturas
    Task<IReadOnlyList<CategoriaActivo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoriaActivo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoriaActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoriaActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoriaActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    // Verificaciones de negocio
    Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default);

    // GetById para actualizar (sin AsNoTracking -> ChangeTracker activo)
    Task<CategoriaActivo?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default);

    // Escritura
    Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default);

    // Actualizar: el repositorio no necesita metodo especial; el servicio mapea y llama SaveChanges.
    // Eliminar
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}