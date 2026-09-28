using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ICategoriaActivoService : IService<CategoriaActivo, int>
{
    new Task<IReadOnlyList<CategoriaActivo>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<CategoriaActivo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
