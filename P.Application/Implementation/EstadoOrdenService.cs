using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EstadoOrdenService : Service<EstadoOrden, int>, IEstadoOrdenService
{
    private readonly IEstadoOrdenRepository _repository;

    public EstadoOrdenService(IEstadoOrdenRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<EstadoOrden>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
