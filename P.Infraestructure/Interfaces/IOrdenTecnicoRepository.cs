using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IOrdenTecnicoRepository : IRepository<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>
{
    new Task<OrdenTecnico> AddAsync(OrdenTecnico entity, CancellationToken cancellationToken = default);
}
