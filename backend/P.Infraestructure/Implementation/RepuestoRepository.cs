using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Domain.DTO;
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

        var lastId = await _context.Repuesto.MaxAsync(r => (int?)r.IdRepuesto, cancellationToken) ?? 0;
        entity.IdRepuesto = lastId + 1;
        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Repuesto entity) => entity.IdRepuesto;

    public async Task<CambioStock?> ActualizarConStockAsync(Repuesto entity, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var actual = await _context.Repuesto.FromSqlInterpolated(
            $"SELECT * FROM [Repuesto] WITH (UPDLOCK) WHERE [IdRepuesto] = {entity.IdRepuesto}")
            .SingleOrDefaultAsync(cancellationToken);
        if (actual is null) return null;

        var stockAnterior = actual.StockActual;
        var minimoAnterior = actual.StockMinimo;
        _context.Entry(actual).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync(cancellationToken);
        var cambio = await _context.Repuesto.AsNoTracking().Where(r => r.IdRepuesto == entity.IdRepuesto)
            .Select(r => new CambioStock(r.IdRepuesto, r.Codigo, r.Nombre,
                stockAnterior, r.StockActual, minimoAnterior, r.StockMinimo))
            .SingleAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return cambio;
    }

    public Task<bool> CodigoExisteAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default)
        => _context.Repuesto.AnyAsync(r => r.IdRepuesto != excluirId && r.Codigo == codigo, cancellationToken);

    public async Task<bool> HasUsoEnOrdenesAsync(int id, CancellationToken cancellationToken = default)
        => await _context.DetalleRepuestoOrden.AnyAsync(d => d.IdRepuesto == id, cancellationToken)
            || await _context.RepuestoPendienteOrden.AnyAsync(p => p.IdRepuesto == id, cancellationToken);

    private IOrderedQueryable<Repuesto> StockBajoQuery => ReadQuery.Where(r => r.StockActual < r.StockMinimo)
        .OrderBy(r => r.Codigo).ThenBy(r => r.IdRepuesto);

    public async Task<IReadOnlyList<Repuesto>> GetStockBajoAsync(CancellationToken cancellationToken = default)
        => await StockBajoQuery.ToListAsync(cancellationToken);

    public async Task<bool> RegistrarEntradaStockAsync(int id, decimal cantidad, CancellationToken cancellationToken = default)
    {
        // decimal(18,2): comprobar el límite en el mismo UPDATE evita desbordamientos
        // y la suma en SQL conserva las entradas concurrentes sin leer el stock antes.
        var limiteAnterior = 9999999999999999.99m - cantidad;
        return await _context.Repuesto
            .Where(repuesto => repuesto.IdRepuesto == id && repuesto.StockActual <= limiteAnterior)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                repuesto => repuesto.StockActual, repuesto => repuesto.StockActual + cantidad), cancellationToken) > 0;
    }

    public async Task AsociarProveedorAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default)
    {
        _context.RepuestoProveedor.Add(relacion);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ActualizarCondicionesAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default)
    {
        var existing = await _context.RepuestoProveedor.SingleOrDefaultAsync(
            rp => rp.IdRepuesto == relacion.IdRepuesto && rp.IdProveedor == relacion.IdProveedor, cancellationToken);
        if (existing is null) return false;
        existing.PrecioOfrecido = relacion.PrecioOfrecido;
        existing.TiempoEntregaDias = relacion.TiempoEntregaDias;
        existing.Descripcion = relacion.Descripcion;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public new async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Repuesto.Include(r => r.RepuestoProveedores)
            .SingleOrDefaultAsync(r => r.IdRepuesto == id, cancellationToken);
        if (entity is null) return false;
        _context.RepuestoProveedor.RemoveRange(entity.RepuestoProveedores);
        _context.Repuesto.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Dictionary<int, int>> CountProveedoresByRepuestoAsync(int[] ids, CancellationToken cancellationToken = default)
    {
        var result = await _context.RepuestoProveedor.Where(rp => ids.Contains(rp.IdRepuesto))
            .GroupBy(rp => rp.IdRepuesto)
            .Select(grupo => new { IdRepuesto = grupo.Key, Cantidad = grupo.Count() })
            .ToDictionaryAsync(item => item.IdRepuesto, item => item.Cantidad, cancellationToken);
        return result;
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

    public async Task<(IReadOnlyList<Repuesto> Repuestos, int Total)> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, bool stockBajo = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var query = stockBajo ? StockBajoQuery : ReadQuery.OrderBy(r => r.IdRepuesto);
        var total = await query.CountAsync(cancellationToken);
        var repuestos = await query.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (repuestos, total);//para entrega 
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
