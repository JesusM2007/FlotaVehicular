using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEspecialidadService
{
    Task<IReadOnlyList<EspecialidadDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EspecialidadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EspecialidadDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EspecialidadDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EspecialidadDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Especialidad entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
