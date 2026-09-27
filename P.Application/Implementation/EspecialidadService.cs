using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EspecialidadService : Service<Especialidad, int>, IEspecialidadService
{
    public EspecialidadService(IEspecialidadRepository repository) : base(repository)
    {
    }
}
