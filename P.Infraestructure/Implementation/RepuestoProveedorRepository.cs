using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoProveedorRepository : Repository<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>, IRepuestoProveedorRepository
{
    private readonly AppDbContext _context;

    public RepuestoProveedorRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<RepuestoProveedor> AddAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override (int IdRepuesto, int IdProveedor) GetKey(RepuestoProveedor entity) => (entity.IdRepuesto, entity.IdProveedor);

    protected override Expression<Func<RepuestoProveedor, bool>> CreateKeyPredicate((int IdRepuesto, int IdProveedor) id)
        => entity => entity.IdRepuesto == id.IdRepuesto && entity.IdProveedor == id.IdProveedor;
}
