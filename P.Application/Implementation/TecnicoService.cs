using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TecnicoService : Service<Tecnico, int>, ITecnicoService
{
    public TecnicoService(ITecnicoRepository repository) : base(repository)
    {
    }
}
