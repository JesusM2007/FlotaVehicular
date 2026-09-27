using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class DetalleRepuestoOrdenService : Service<DetalleRepuestoOrden, int>, IDetalleRepuestoOrdenService
{
    public DetalleRepuestoOrdenService(IDetalleRepuestoOrdenRepository repository) : base(repository)
    {
    }
}
