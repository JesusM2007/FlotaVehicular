using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class DetalleRepuestoOrdenService : Service<DetalleRepuestoOrden, int>, IDetalleRepuestoOrdenService
{
    private readonly IDetalleRepuestoOrdenRepository _repository;

    public DetalleRepuestoOrdenService(IDetalleRepuestoOrdenRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<DetalleRepuestoOrden>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
