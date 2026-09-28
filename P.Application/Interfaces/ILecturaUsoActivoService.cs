using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ILecturaUsoActivoService : IService<LecturaUsoActivo, int>
{
    new Task<IReadOnlyList<LecturaUsoActivo>> GetAllAsync(CancellationToken cancellationToken = default);
}
