using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ILecturaUsoActivoRepository : IRepository<LecturaUsoActivo, int>
{
    new Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default);
}
