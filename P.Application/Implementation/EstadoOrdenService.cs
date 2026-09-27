using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EstadoOrdenService : Service<EstadoOrden, int>, IEstadoOrdenService
{
    public EstadoOrdenService(IEstadoOrdenRepository repository) : base(repository)
    {
    }
}
