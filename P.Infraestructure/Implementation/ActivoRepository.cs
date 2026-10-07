using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ActivoRepository : Repository<Activo, int>, IActivoRepository
{
    private readonly AppDbContext _context;

    public ActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Activo entity) => entity.IdActivo;

    protected override Expression<Func<Activo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdActivo == id;

    // Las listas muestran el nombre de la categoria y del estado, y la margen de aviso
    // de la categoria: lo que necesita ActivoListDto.
    protected override IQueryable<Activo> ReadQuery
        => base.ReadQuery
            .Include(entity => entity.CategoriaActivo)
            .Include(entity => entity.EstadoActivo);

    public async Task<IReadOnlyList<Activo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Activo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdActivo)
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

    public async Task<IReadOnlyList<Activo>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(name))
            .OrderBy(entity => entity.IdActivo)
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

    public async Task<IReadOnlyList<Activo>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdCategoriaActivo == idCategoriaActivo)
            .OrderBy(entity => entity.IdActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Activo>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoActivo == idEstadoActivo)
            .OrderBy(entity => entity.IdActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Activo>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.CostoReferencia >= price)
            .OrderBy(entity => entity.IdActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Activo>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.CostoReferencia)
            .ThenBy(entity => entity.IdActivo)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
