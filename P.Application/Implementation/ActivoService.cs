using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ActivoService : Service<Activo, int>, IActivoService
{
    public ActivoService(IActivoRepository repository) : base(repository)
    {
    }
}
