using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITecnicoEspecialidadRepository : IRepository<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>
{
    new Task<TecnicoEspecialidad> AddAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> FindByNivelCertificacionAsync(string nivelCertificacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> GetByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default);
}
