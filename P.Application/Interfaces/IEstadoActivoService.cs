using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEstadoActivoService : IService<EstadoActivo, int>
{
    new Task<IReadOnlyList<EstadoActivo>> GetAllAsync(CancellationToken cancellationToken = default);
}
