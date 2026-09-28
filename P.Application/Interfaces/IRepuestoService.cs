using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoService : IService<Repuesto, int>
{
    new Task<IReadOnlyList<Repuesto>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<Repuesto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
