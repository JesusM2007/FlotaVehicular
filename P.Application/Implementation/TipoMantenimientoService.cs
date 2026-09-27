using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TipoMantenimientoService : Service<TipoMantenimiento, int>, ITipoMantenimientoService
{
    public TipoMantenimientoService(ITipoMantenimientoRepository repository) : base(repository)
    {
    }
}
