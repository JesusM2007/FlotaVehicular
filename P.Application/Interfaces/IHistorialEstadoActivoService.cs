using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoActivoService
{
    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<HistorialEstadoActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
