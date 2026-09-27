using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RolService : Service<Rol, int>, IRolService
{
    public RolService(IRolRepository repository) : base(repository)
    {
    }
}
