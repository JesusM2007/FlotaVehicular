using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITecnicoService : IService<Tecnico, int>
{
    new Task<IReadOnlyList<Tecnico>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<Tecnico?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
