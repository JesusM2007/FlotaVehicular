using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoPendienteOrdenService
{
    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RepuestoPendienteOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
