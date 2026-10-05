using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class DetalleRepuestoOrdenRepository : Repository<DetalleRepuestoOrden, int>, IDetalleRepuestoOrdenRepository
{
    private readonly AppDbContext _context;

    public DetalleRepuestoOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(DetalleRepuestoOrden entity) => entity.IdDetalleRepuestoOrden;

    protected override Expression<Func<DetalleRepuestoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdDetalleRepuestoOrden == id;

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaUso)
            .ThenBy(entity => entity.IdDetalleRepuestoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdDetalleRepuestoOrden)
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

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetByRepuestosUtilizadosAsync(int idRepuestosUtilizados, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdRepuestosUtilizados == idRepuestosUtilizados)
            .OrderBy(entity => entity.IdDetalleRepuestoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdRepuesto == idRepuesto)
            .OrderBy(entity => entity.IdDetalleRepuestoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.CostoUnitarioAplicado >= price)
            .OrderBy(entity => entity.IdDetalleRepuestoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrden>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.CostoUnitarioAplicado)
            .ThenBy(entity => entity.IdDetalleRepuestoOrden)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
