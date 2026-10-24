using P.Domain.Entities;

namespace P.Application.Interfaces.Repositories;

public interface ITecnicoRepository : IRepository<Tecnico, int>
{
    new Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<bool> IdentificacionExisteAsync(string identificacion, int? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> HasOrdenesAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetDisponiblesByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default);

    Task<bool> TieneEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default);

    Task AsociarEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default);

    Task<bool> DesasociarEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default);

    new Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Tecnico> Items, int TotalRecords)> SearchAsync(P.Domain.DTO.TecnicoSearchDto search, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> CountEspecialidadesByTecnicoAsync(int[] ids, CancellationToken cancellationToken = default);
}
