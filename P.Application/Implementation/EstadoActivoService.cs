using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EstadoActivoService : Service<EstadoActivo, int>, IEstadoActivoService
{
    public EstadoActivoService(IEstadoActivoRepository repository) : base(repository)
    {
    }
}
