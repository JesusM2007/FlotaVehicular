using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Application.Interfaces.Repositories;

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

        var lastId = await _context.Tecnico.MaxAsync(t => (int?)t.IdTecnico, cancellationToken) ?? 0;
        entity.IdTecnico = lastId + 1;
        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Tecnico entity) => entity.IdTecnico;

    public Task<bool> IdentificacionExisteAsync(string identificacion, int? excluirId = null, CancellationToken cancellationToken = default)
        => _context.Tecnico.AnyAsync(t => t.IdTecnico != excluirId && t.Identificacion == identificacion, cancellationToken);

    public Task<bool> HasOrdenesAsync(int id, CancellationToken cancellationToken = default)
        => _context.OrdenTecnico.AnyAsync(ot => ot.IdTecnico == id, cancellationToken);

    public async Task<IReadOnlyList<Tecnico>> GetDisponiblesByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
        => await ReadQuery.Where(t => t.Activo && t.Disponible
                && t.TecnicoEspecialidades.Any(te => te.IdEspecialidad == idEspecialidad))
            .OrderBy(t => t.NombreCompleto).ThenBy(t => t.IdTecnico).ToListAsync(cancellationToken);

    public Task<bool> TieneEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default)
        => _context.TecnicoEspecialidad.AnyAsync(te => te.IdTecnico == id && te.IdEspecialidad == idEspecialidad, cancellationToken);

    public async Task AsociarEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default)
    {
        _context.TecnicoEspecialidad.Add(relacion);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DesasociarEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var relacion = await _context.TecnicoEspecialidad.SingleOrDefaultAsync(
            te => te.IdTecnico == id && te.IdEspecialidad == idEspecialidad, cancellationToken);
        if (relacion is null) return false;
        _context.TecnicoEspecialidad.Remove(relacion);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public new async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Tecnico.Include(t => t.TecnicoEspecialidades)
            .SingleOrDefaultAsync(t => t.IdTecnico == id, cancellationToken);
        if (entity is null) return false;
        // Una sola escritura transaccional: elimina los vínculos, nunca las especialidades ni las órdenes.
        _context.TecnicoEspecialidad.RemoveRange(entity.TecnicoEspecialidades);
        _context.Tecnico.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(IEnumerable<Tecnico> Items, int TotalRecords)> SearchAsync(P.Domain.DTO.TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        IQueryable<Tecnico> query = ReadQuery;
        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(tecnico => tecnico.NombreCompleto.Contains(search.Name));
        if (search.IdEspecialidad.HasValue)
            query = query.Where(tecnico => tecnico.TecnicoEspecialidades.Any(te => te.IdEspecialidad == search.IdEspecialidad.Value));
        if (search.Disponible.HasValue)
            query = query.Where(tecnico => tecnico.Disponible == search.Disponible.Value);

        var totalRecords = await query.CountAsync(cancellationToken);
        query = search.SortBy.ToLowerInvariant() switch
        {
            "tarifa" => search.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(tecnico => tecnico.TarifaHora).ThenBy(tecnico => tecnico.IdTecnico)
                : query.OrderBy(tecnico => tecnico.TarifaHora).ThenBy(tecnico => tecnico.IdTecnico),
            _ => search.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(tecnico => tecnico.NombreCompleto).ThenBy(tecnico => tecnico.IdTecnico)
                : query.OrderBy(tecnico => tecnico.NombreCompleto).ThenBy(tecnico => tecnico.IdTecnico)
        };

        var items = await query.Skip((search.PageNumber - 1) * search.PageSize)
            .Take(search.PageSize).ToListAsync(cancellationToken);
        return (items, totalRecords);
    }

    public async Task<Dictionary<int, int>> CountEspecialidadesByTecnicoAsync(int[] ids, CancellationToken cancellationToken = default)
    {
        var result = await _context.TecnicoEspecialidad.Where(te => ids.Contains(te.IdTecnico))
            .GroupBy(te => te.IdTecnico)
            .Select(grupo => new { IdTecnico = grupo.Key, Cantidad = grupo.Count() })
            .ToDictionaryAsync(item => item.IdTecnico, item => item.Cantidad, cancellationToken);
        return result;
    }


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
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 50);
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
