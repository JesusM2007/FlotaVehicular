using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestosUtilizadosRepository : Repository<RepuestosUtilizados, int>, IRepuestosUtilizadosRepository
{
    private readonly AppDbContext _context;

    public RepuestosUtilizadosRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(RepuestosUtilizados entity) => entity.IdRepuestosUtilizados;

    protected override Expression<Func<RepuestosUtilizados, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestosUtilizados == id;

    public async Task<IReadOnlyList<RepuestosUtilizados>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaRegistro)
            .ThenBy(entity => entity.IdRepuestosUtilizados)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestosUtilizados>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdRepuestosUtilizados)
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

    public async Task<IReadOnlyList<RepuestosUtilizados>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdOrdenMantenimiento == idOrdenMantenimiento)
            .OrderBy(entity => entity.IdRepuestosUtilizados)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestosUtilizados>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.CostoTotal >= price)
            .OrderBy(entity => entity.IdRepuestosUtilizados)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestosUtilizados>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.CostoTotal)
            .ThenBy(entity => entity.IdRepuestosUtilizados)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
