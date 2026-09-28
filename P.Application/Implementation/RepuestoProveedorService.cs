using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoProveedorService : Service<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>, IRepuestoProveedorService
{
    private readonly IRepuestoProveedorRepository _repository;

    public RepuestoProveedorService(IRepuestoProveedorRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<RepuestoProveedor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
