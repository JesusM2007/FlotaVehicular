using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITecnicoEspecialidadService
{
    Task<IReadOnlyList<TecnicoEspecialidadDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TecnicoEspecialidadDto?> GetByIdAsync((int IdTecnico, int IdEspecialidad) id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidadDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidadDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidadDto>> FindByNivelCertificacionAsync(string nivelCertificacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidadDto>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidadDto>> GetByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default);

    Task<TecnicoEspecialidad> AddAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync((int IdTecnico, int IdEspecialidad) id, CancellationToken cancellationToken = default);
}
