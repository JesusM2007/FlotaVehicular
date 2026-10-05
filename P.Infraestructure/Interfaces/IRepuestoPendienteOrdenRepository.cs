using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoPendienteOrdenRepository : IRepository<RepuestoPendienteOrden, int>
{
    new Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default);
}
