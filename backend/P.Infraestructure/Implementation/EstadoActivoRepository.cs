using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Application.Interfaces.Repositories;

namespace P.Infraestructure.Implementation;

public class EstadoActivoRepository : Repository<EstadoActivo, int>, IEstadoActivoRepository
{
    private readonly AppDbContext _context;

    public EstadoActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<EstadoActivo> AddAsync(EstadoActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(EstadoActivo entity) => entity.IdEstadoActivo;

    protected override Expression<Func<EstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEstadoActivo == id;

    public async Task<IReadOnlyList<EstadoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<EstadoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdEstadoActivo)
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

    public async Task<IReadOnlyList<EstadoActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(name))
            .OrderBy(entity => entity.IdEstadoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }
}
