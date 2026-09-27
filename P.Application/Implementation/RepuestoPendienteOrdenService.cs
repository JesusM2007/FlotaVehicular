using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoPendienteOrdenService : Service<RepuestoPendienteOrden, int>, IRepuestoPendienteOrdenService
{
    public RepuestoPendienteOrdenService(IRepuestoPendienteOrdenRepository repository) : base(repository)
    {
    }
}
