using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ProveedorService : Service<Proveedor, int>, IProveedorService
{
    public ProveedorService(IProveedorRepository repository) : base(repository)
    {
    }
}
