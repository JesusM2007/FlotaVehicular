using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ILecturaUsoActivoRepository : IRepository<LecturaUsoActivo, int>
{
    new Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LecturaUsoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LecturaUsoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LecturaUsoActivo>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LecturaUsoActivo>> GetByUsuarioRegistroAsync(int idUsuarioRegistro, CancellationToken cancellationToken = default);
}
