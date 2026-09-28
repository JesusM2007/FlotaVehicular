using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoPendienteOrdenService : IService<RepuestoPendienteOrden, int>
{
    new Task<IReadOnlyList<RepuestoPendienteOrden>> GetAllAsync(CancellationToken cancellationToken = default);
}
