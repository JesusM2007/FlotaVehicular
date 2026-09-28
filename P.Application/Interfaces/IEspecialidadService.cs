using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IEspecialidadService : IService<Especialidad, int>
{
    new Task<IReadOnlyList<Especialidad>> GetAllAsync(CancellationToken cancellationToken = default);
}
