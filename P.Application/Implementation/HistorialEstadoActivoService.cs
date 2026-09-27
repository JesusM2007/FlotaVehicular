using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoActivoService : Service<HistorialEstadoActivo, int>, IHistorialEstadoActivoService
{
    public HistorialEstadoActivoService(IHistorialEstadoActivoRepository repository) : base(repository)
    {
    }
}
