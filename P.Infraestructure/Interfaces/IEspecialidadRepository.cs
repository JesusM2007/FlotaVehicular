using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IEspecialidadRepository : IRepository<Especialidad, int>
{
    new Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default);
}
