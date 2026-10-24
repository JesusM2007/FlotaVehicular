using P.Domain.Entities;

namespace P.Application.Interfaces.Repositories;

public interface IEspecialidadRepository : IRepository<Especialidad, int>
{
    new Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Especialidad>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Especialidad>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Especialidad>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> HasReferencesAsync(int id, CancellationToken cancellationToken = default);

}
