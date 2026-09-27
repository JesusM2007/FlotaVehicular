using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenTecnicoService : Service<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>, IOrdenTecnicoService
{
    public OrdenTecnicoService(IOrdenTecnicoRepository repository) : base(repository)
    {
    }
}
