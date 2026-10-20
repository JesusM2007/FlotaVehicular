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

        // Se mantiene ValueGeneratedNever, igual que Product en ERP10.
        var lastId = await _context.Tecnico.MaxAsync(tecnico => (int?)tecnico.IdTecnico, cancellationToken) ?? 0;
        entity.IdTecnico = lastId + 1;

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Tecnico entity) => entity.IdTecnico;

    public async Task<IReadOnlyList<Tecnico>> SearchAsync(int? idEspecialidad, bool? disponible, CancellationToken cancellationToken = default)
    {
        var query = ReadQuery;
        if (idEspecialidad.HasValue)
            query = query.Where(tecnico => tecnico.TecnicoEspecialidades.Any(te => te.IdEspecialidad == idEspecialidad.Value));
        if (disponible.HasValue)
            query = query.Where(tecnico => tecnico.Disponible == disponible.Value);
        var result = await query.OrderBy(tecnico => tecnico.NombreCompleto).ThenBy(tecnico => tecnico.IdTecnico).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<bool> IdentificacionExistsAsync(string identificacion, int? excluirId = null, CancellationToken cancellationToken = default)
    {
        var result = await _context.Tecnico.AnyAsync(tecnico => tecnico.Identificacion == identificacion
            && (excluirId == null || tecnico.IdTecnico != excluirId), cancellationToken);
        return result;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Tecnico.AnyAsync(tecnico => tecnico.IdTecnico == id, cancellationToken);
        return result;
    }

    public async Task<bool> EspecialidadExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Especialidad.AnyAsync(especialidad => especialidad.IdEspecialidad == id, cancellationToken);
        return result;
    }

    public async Task<Dictionary<int, int>> CountEspecialidadesByTecnicoAsync(int[] ids, CancellationToken cancellationToken = default)
    {
        var result = await _context.TecnicoEspecialidad.Where(te => ids.Contains(te.IdTecnico))
            .GroupBy(te => te.IdTecnico)
            .Select(grupo => new { IdTecnico = grupo.Key, Cantidad = grupo.Count() })
            .ToDictionaryAsync(item => item.IdTecnico, item => item.Cantidad, cancellationToken);
        return result;
    }

    public async Task<TecnicoEspecialidad?> GetEspecialidadAsync(int idTecnico, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var result = await _context.TecnicoEspecialidad.SingleOrDefaultAsync(te => te.IdTecnico == idTecnico
            && te.IdEspecialidad == idEspecialidad, cancellationToken);
        return result;
    }

    public async Task AddEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default)
    {
        _context.TecnicoEspecialidad.Add(relacion);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default)
    {
        _context.TecnicoEspecialidad.Remove(relacion);
        await _context.SaveChangesAsync(cancellationToken);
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
