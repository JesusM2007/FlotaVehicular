using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITipoMantenimientoService
{
    Task<IReadOnlyList<TipoMantenimientoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TipoMantenimientoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TipoMantenimientoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TipoMantenimientoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TipoMantenimientoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TipoMantenimientoDto>> GetByEspecialidadRequeridaAsync(int idEspecialidadRequerida, CancellationToken cancellationToken = default);

    Task<TipoMantenimiento> AddAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
