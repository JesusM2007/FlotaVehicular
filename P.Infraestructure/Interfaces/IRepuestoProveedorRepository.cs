using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoProveedorRepository : IRepository<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>
{
    new Task<RepuestoProveedor> AddAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default);
}
