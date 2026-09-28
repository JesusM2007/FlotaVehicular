using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IActivoRepository : IRepository<Activo, int>
{
    new Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);
}
