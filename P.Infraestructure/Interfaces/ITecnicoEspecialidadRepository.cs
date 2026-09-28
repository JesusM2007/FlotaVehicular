using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITecnicoEspecialidadRepository : IRepository<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>
{
    new Task<TecnicoEspecialidad> AddAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default);
}
