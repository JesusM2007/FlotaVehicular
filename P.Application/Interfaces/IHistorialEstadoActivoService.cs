using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoActivoService
{
    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<HistorialEstadoActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
