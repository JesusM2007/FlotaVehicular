using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface ITecnicoRepository : IRepository<Tecnico, int>
{
    new Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Tecnico>> SearchAsync(int? idEspecialidad, bool? disponible, CancellationToken cancellationToken = default);
    Task<bool> IdentificacionExistsAsync(string identificacion, int? excluirId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> EspecialidadExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> CountEspecialidadesByTecnicoAsync(int[] ids, CancellationToken cancellationToken = default);
    Task<TecnicoEspecialidad?> GetEspecialidadAsync(int idTecnico, int idEspecialidad, CancellationToken cancellationToken = default);
    Task AddEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default);
    Task RemoveEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default);
}
