using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ProveedorRepository : Repository<Proveedor, int>, IProveedorRepository
{
    public ProveedorRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Proveedor entity) => entity.IdProveedor;

    protected override Expression<Func<Proveedor, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdProveedor == id;
}
