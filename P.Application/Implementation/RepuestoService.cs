using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoService : Service<Repuesto, int>, IRepuestoService
{
    public RepuestoService(IRepuestoRepository repository) : base(repository)
    {
    }
}
