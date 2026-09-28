using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoActivoService : Service<HistorialEstadoActivo, int>, IHistorialEstadoActivoService
{
    private readonly IHistorialEstadoActivoRepository _repository;

    public HistorialEstadoActivoService(IHistorialEstadoActivoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<HistorialEstadoActivo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
