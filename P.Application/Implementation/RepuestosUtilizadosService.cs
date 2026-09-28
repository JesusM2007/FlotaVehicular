using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestosUtilizadosService : Service<RepuestosUtilizados, int>, IRepuestosUtilizadosService
{
    private readonly IRepuestosUtilizadosRepository _repository;

    public RepuestosUtilizadosService(IRepuestosUtilizadosRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<RepuestosUtilizados>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
