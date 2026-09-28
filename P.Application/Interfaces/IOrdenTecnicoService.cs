using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenTecnicoService : IService<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>
{
    new Task<IReadOnlyList<OrdenTecnico>> GetAllAsync(CancellationToken cancellationToken = default);
}
