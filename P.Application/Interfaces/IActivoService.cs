using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IActivoService : IService<Activo, int>
{
    new Task<IReadOnlyList<Activo>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<Activo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
