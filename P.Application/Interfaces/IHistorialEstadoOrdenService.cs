using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoOrdenService : IService<HistorialEstadoOrden, int>
{
    new Task<IReadOnlyList<HistorialEstadoOrden>> GetAllAsync(CancellationToken cancellationToken = default);
}
