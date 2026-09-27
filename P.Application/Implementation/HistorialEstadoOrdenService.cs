using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoOrdenService : Service<HistorialEstadoOrden, int>, IHistorialEstadoOrdenService
{
    public HistorialEstadoOrdenService(IHistorialEstadoOrdenRepository repository) : base(repository)
    {
    }
}
