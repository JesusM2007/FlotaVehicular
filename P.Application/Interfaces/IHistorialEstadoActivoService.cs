using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IHistorialEstadoActivoService : IService<HistorialEstadoActivo, int>
{
    new Task<IReadOnlyList<HistorialEstadoActivo>> GetAllAsync(CancellationToken cancellationToken = default);
}
