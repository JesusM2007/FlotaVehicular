using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ProveedorRepository : Repository<Proveedor, int>, IProveedorRepository
{
    private readonly AppDbContext _context;

    public ProveedorRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Proveedor> AddAsync(Proveedor entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Proveedor entity) => entity.IdProveedor;

    protected override Expression<Func<Proveedor, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdProveedor == id;
}
