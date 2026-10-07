using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TecnicoRepository : Repository<Tecnico, int>, ITecnicoRepository
{
    private readonly AppDbContext _context;

    public TecnicoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Tecnico entity) => entity.IdTecnico;

    protected override Expression<Func<Tecnico, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdTecnico == id;

    // Detalle: el TecnicoDetailDto anida las especialidades; la tabla intermedia
    // TecnicoEspecialidad no se expone, se llega a Especialidad con ThenInclude.
    public override async Task<Tecnico?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Include(entity => entity.TecnicoEspecialidades)
                .ThenInclude(te => te.Especialidad)
            .SingleOrDefaultAsync(CreateKeyPredicate(id), cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Tecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.NombreCompleto)
            .ThenBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Tecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdTecnico)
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

    public async Task<IReadOnlyList<Tecnico>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.NombreCompleto.Contains(name))
            .OrderBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Tecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.TarifaHora >= price && entity.Activo)
            .OrderBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Tecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.Activo)
            .OrderByDescending(entity => entity.TarifaHora)
            .ThenBy(entity => entity.IdTecnico)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
