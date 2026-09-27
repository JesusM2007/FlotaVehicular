using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TecnicoEspecialidadService : Service<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>, ITecnicoEspecialidadService
{
    public TecnicoEspecialidadService(ITecnicoEspecialidadRepository repository) : base(repository)
    {
    }
}
