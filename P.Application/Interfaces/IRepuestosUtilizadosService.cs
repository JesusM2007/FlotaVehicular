using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestosUtilizadosService : IService<RepuestosUtilizados, int>
{
    new Task<IReadOnlyList<RepuestosUtilizados>> GetAllAsync(CancellationToken cancellationToken = default);
}
