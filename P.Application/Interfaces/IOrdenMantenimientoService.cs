using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenMantenimientoService : IService<OrdenMantenimiento, int>
{
    new Task<IReadOnlyList<OrdenMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<OrdenMantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
