using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ICategoriaActivoRepository : IRepository<CategoriaActivo, int>
{
    new Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default);
}
