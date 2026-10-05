using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestoPendienteOrdenRepository : Repository<RepuestoPendienteOrden, int>, IRepuestoPendienteOrdenRepository
{
    private readonly AppDbContext _context;

    public RepuestoPendienteOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(RepuestoPendienteOrden entity) => entity.IdRepuestoPendienteOrden;

    protected override Expression<Func<RepuestoPendienteOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestoPendienteOrden == id;

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaSolicitud)
            .ThenBy(entity => entity.IdRepuestoPendienteOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdRepuestoPendienteOrden)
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

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(estado);
        estado = estado.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Estado.Contains(estado))
            .OrderBy(entity => entity.IdRepuestoPendienteOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdOrdenMantenimiento == idOrdenMantenimiento)
            .OrderBy(entity => entity.IdRepuestoPendienteOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdRepuesto == idRepuesto)
            .OrderBy(entity => entity.IdRepuestoPendienteOrden)
            .ToListAsync(cancellationToken);
        return response;
    }
}
