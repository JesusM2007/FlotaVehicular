using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITecnicoRepository : IRepository<Tecnico, int>
{
    new Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);
}
