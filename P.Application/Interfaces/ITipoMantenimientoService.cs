using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ITipoMantenimientoService : IService<TipoMantenimiento, int>
{
    new Task<IReadOnlyList<TipoMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default);
}
