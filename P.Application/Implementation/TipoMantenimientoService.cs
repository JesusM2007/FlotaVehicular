using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TipoMantenimientoService : Service<TipoMantenimiento, int>, ITipoMantenimientoService
{
    private readonly ITipoMantenimientoRepository _repository;

    public TipoMantenimientoService(ITipoMantenimientoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<TipoMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
