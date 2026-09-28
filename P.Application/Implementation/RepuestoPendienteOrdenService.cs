using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoPendienteOrdenService : Service<RepuestoPendienteOrden, int>, IRepuestoPendienteOrdenService
{
    private readonly IRepuestoPendienteOrdenRepository _repository;

    public RepuestoPendienteOrdenService(IRepuestoPendienteOrdenRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<RepuestoPendienteOrden>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
