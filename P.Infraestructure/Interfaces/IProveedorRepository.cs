using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IProveedorRepository : IRepository<Proveedor, int>
{
    new Task<Proveedor> AddAsync(Proveedor entity, CancellationToken cancellationToken = default);
}
