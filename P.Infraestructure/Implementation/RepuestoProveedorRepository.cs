using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoProveedorRepository : Repository<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>, IRepuestoProveedorRepository
{
    public RepuestoProveedorRepository(AppDbContext context) : base(context)
    {
    }

    protected override (int IdRepuesto, int IdProveedor) GetKey(RepuestoProveedor entity) => (entity.IdRepuesto, entity.IdProveedor);

    protected override Expression<Func<RepuestoProveedor, bool>> CreateKeyPredicate((int IdRepuesto, int IdProveedor) id)
        => entity => entity.IdRepuesto == id.IdRepuesto && entity.IdProveedor == id.IdProveedor;
}
