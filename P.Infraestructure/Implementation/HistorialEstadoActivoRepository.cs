using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class HistorialEstadoActivoRepository : Repository<HistorialEstadoActivo, int>, IHistorialEstadoActivoRepository
{
    private readonly AppDbContext _context;

    public HistorialEstadoActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(HistorialEstadoActivo entity) => entity.IdHistorialEstadoActivo;

    protected override Expression<Func<HistorialEstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdHistorialEstadoActivo == id;

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaCambio)
            .ThenBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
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

    public async Task<IReadOnlyList<HistorialEstadoActivo>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(observacion);
        observacion = observacion.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Observacion != null && entity.Observacion.Contains(observacion))
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdActivo == idActivo)
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoAnterior == idEstadoAnterior)
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoNuevo == idEstadoNuevo)
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdUsuario == idUsuario)
            .OrderBy(entity => entity.IdHistorialEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }
}
