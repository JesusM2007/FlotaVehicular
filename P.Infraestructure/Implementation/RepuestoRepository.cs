using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoRepository : Repository<Repuesto, int>, IRepuestoRepository
{
    private readonly AppDbContext _context;

    public RepuestoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        // Se conserva ValueGeneratedNever, igual que Product en ERP10.
        var lastId = await _context.Repuesto.MaxAsync(repuesto => (int?)repuesto.IdRepuesto, cancellationToken) ?? 0;
        entity.IdRepuesto = lastId + 1;

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Repuesto entity) => entity.IdRepuesto;

    public async Task<IReadOnlyList<Repuesto>> GetStockBajoAsync(CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.Where(repuesto => repuesto.StockActual < repuesto.StockMinimo)
            .OrderBy(repuesto => repuesto.Codigo).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<bool> CodigoExistsAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default)
    {
        var result = await _context.Repuesto.AnyAsync(repuesto => repuesto.Codigo == codigo
            && (excluirId == null || repuesto.IdRepuesto != excluirId), cancellationToken);
        return result;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Repuesto.AnyAsync(repuesto => repuesto.IdRepuesto == id, cancellationToken);
        return result;
    }

    public async Task<bool> ProveedorExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Proveedor.AnyAsync(proveedor => proveedor.IdProveedor == id, cancellationToken);
        return result;
    }

    public async Task<Dictionary<int, int>> CountProveedoresByRepuestoAsync(int[] ids, CancellationToken cancellationToken = default)
    {
        var result = await _context.RepuestoProveedor.Where(rp => ids.Contains(rp.IdRepuesto))
            .GroupBy(rp => rp.IdRepuesto)
            .Select(grupo => new { IdRepuesto = grupo.Key, Cantidad = grupo.Count() })
            .ToDictionaryAsync(item => item.IdRepuesto, item => item.Cantidad, cancellationToken);
        return result;
    }

    // Entidad rastreada para editar únicamente las condiciones de esta asociación.
    public async Task<RepuestoProveedor?> GetProveedorAsync(int idRepuesto, int idProveedor, CancellationToken cancellationToken = default)
    {
        var result = await _context.RepuestoProveedor.SingleOrDefaultAsync(rp => rp.IdRepuesto == idRepuesto
            && rp.IdProveedor == idProveedor, cancellationToken);
        return result;
    }

    public async Task AddProveedorAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default)
    {
        _context.RepuestoProveedor.Add(relacion);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    protected override Expression<Func<Repuesto, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuesto == id;

    // Detalle: el RepuestoDetailDto anida los proveedores; la tabla intermedia
    // RepuestoProveedor no se expone, se llega a Proveedor con ThenInclude.
    public override async Task<Repuesto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Include(entity => entity.RepuestoProveedores)
                .ThenInclude(rp => rp.Proveedor)
            .SingleOrDefaultAsync(CreateKeyPredicate(id), cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Repuesto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdRepuesto)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Repuesto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdRepuesto)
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

    public async Task<IReadOnlyList<Repuesto>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(name))
            .OrderBy(entity => entity.IdRepuesto)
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
}
