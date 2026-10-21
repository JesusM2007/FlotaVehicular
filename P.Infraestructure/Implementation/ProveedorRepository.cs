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

        var lastId = await _context.Proveedor.MaxAsync(proveedor => (int?)proveedor.IdProveedor, cancellationToken) ?? 0;
        entity.IdProveedor = lastId + 1;

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Proveedor entity) => entity.IdProveedor;

    public override async Task<Proveedor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.Include(proveedor => proveedor.RepuestoProveedores)
            .ThenInclude(rp => rp.Repuesto)
            .SingleOrDefaultAsync(proveedor => proveedor.IdProveedor == id, cancellationToken);
        return result;
    }

    protected override Expression<Func<Proveedor, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdProveedor == id;

    public async Task<IReadOnlyList<Proveedor>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Proveedor>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdProveedor)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .CountAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Proveedor>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(name))
            .OrderBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }
}
