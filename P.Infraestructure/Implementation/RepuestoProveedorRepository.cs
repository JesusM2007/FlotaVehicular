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

    public async Task<IReadOnlyList<RepuestoProveedor>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoProveedor>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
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

    public async Task<IReadOnlyList<RepuestoProveedor>> FindByDescripcionAsync(string descripcion, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion);
        descripcion = descripcion.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Descripcion.Contains(descripcion))
            .OrderBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        description = description.Trim();

        var response = await ReadQuery
            .AnyAsync(entity => entity.Descripcion.Contains(description), cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoProveedor>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdRepuesto == idRepuesto)
            .OrderBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoProveedor>> GetByProveedorAsync(int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdProveedor == idProveedor)
            .OrderBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoProveedor>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.PrecioOfrecido >= price)
            .OrderBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoProveedor>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.PrecioOfrecido)
            .ThenBy(entity => entity.IdRepuesto)
            .ThenBy(entity => entity.IdProveedor)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
