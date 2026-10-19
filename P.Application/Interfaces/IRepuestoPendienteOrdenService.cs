using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoPendienteOrdenService
{
    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<RepuestoPendienteOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
