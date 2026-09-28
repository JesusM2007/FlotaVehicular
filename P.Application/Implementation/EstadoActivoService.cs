using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EstadoActivoService : Service<EstadoActivo, int>, IEstadoActivoService
{
    private readonly IEstadoActivoRepository _repository;

    public EstadoActivoService(IEstadoActivoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<EstadoActivo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
