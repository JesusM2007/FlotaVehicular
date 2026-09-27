using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class UsuarioService : Service<Usuario, int>, IUsuarioService
{
    public UsuarioService(IUsuarioRepository repository) : base(repository)
    {
    }
}
