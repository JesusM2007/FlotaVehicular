using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITecnicoEspecialidadService : IService<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>
{
    new Task<IReadOnlyList<TecnicoEspecialidad>> GetAllAsync(CancellationToken cancellationToken = default);
}
