using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IProveedorService : IService<Proveedor, int>
{
    new Task<IReadOnlyList<Proveedor>> GetAllAsync(CancellationToken cancellationToken = default);

    new Task<Proveedor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
