using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoOrdenRepository : Repository<HistorialEstadoOrden, int>, IHistorialEstadoOrdenRepository
{
    private readonly AppDbContext _context;

    public HistorialEstadoOrdenRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(HistorialEstadoOrden entity) => entity.IdHistorialEstadoOrden;

    protected override Expression<Func<HistorialEstadoOrden, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoOrden == id;

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaCambio)
            .ThenBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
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

    public async Task<IReadOnlyList<HistorialEstadoOrden>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(observacion);
        observacion = observacion.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Observacion != null && entity.Observacion.Contains(observacion))
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdOrdenMantenimiento == idOrdenMantenimiento)
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoAnterior == idEstadoAnterior)
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoNuevo == idEstadoNuevo)
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdUsuario == idUsuario)
            .OrderBy(entity => entity.IdHistorialEstadoOrden)
            .ToListAsync(cancellationToken);
        return response;
    }
}
