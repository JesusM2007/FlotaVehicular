using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenMantenimientoService : Service<OrdenMantenimiento, int>, IOrdenMantenimientoService
{
    public OrdenMantenimientoService(IOrdenMantenimientoRepository repository) : base(repository)
    {
    }
}
