using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEstadoOrdenService : IService<EstadoOrden, int>
{
    new Task<IReadOnlyList<EstadoOrden>> GetAllAsync(CancellationToken cancellationToken = default);
}
