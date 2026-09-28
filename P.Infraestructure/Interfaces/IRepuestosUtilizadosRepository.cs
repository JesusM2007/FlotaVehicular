using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestosUtilizadosRepository : IRepository<RepuestosUtilizados, int>
{
    new Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default);
}
