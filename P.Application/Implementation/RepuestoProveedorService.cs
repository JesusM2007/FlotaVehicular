using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoProveedorService : Service<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>, IRepuestoProveedorService
{
    public RepuestoProveedorService(IRepuestoProveedorRepository repository) : base(repository)
    {
    }
}
