using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RolRepository : Repository<Rol, int>, IRolRepository
{
    private readonly AppDbContext _context;

    public RolRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<IReadOnlyList<Rol>> FindByNameAsync(string nombre, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        nombre = nombre.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(nombre))
            .OrderBy(entity => entity.Nombre)
            .ThenBy(entity => entity.IdRol)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .CountAsync(cancellationToken);
        return response;
    }

    protected override int GetKey(Rol entity) => entity.IdRol;

    protected override Expression<Func<Rol, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRol == id;

    public async Task<IReadOnlyList<Rol>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdRol)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Rol>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdRol)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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
