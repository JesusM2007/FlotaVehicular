using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Application.Interfaces.Repositories;

namespace P.Infraestructure.Implementation;

public class EspecialidadRepository : Repository<Especialidad, int>, IEspecialidadRepository
{
    private readonly AppDbContext _context;

    public EspecialidadRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        var lastId = await _context.Especialidad.MaxAsync(e => (int?)e.IdEspecialidad, cancellationToken) ?? 0;
        entity.IdEspecialidad = lastId + 1;
        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Especialidad entity) => entity.IdEspecialidad;

    public Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default)
        => _context.Especialidad.AnyAsync(e => e.IdEspecialidad != excluirId && e.Nombre == nombre, cancellationToken);

    public async Task<bool> HasReferencesAsync(int id, CancellationToken cancellationToken = default)
        => await _context.TecnicoEspecialidad.AnyAsync(te => te.IdEspecialidad == id, cancellationToken)
            || await _context.TipoMantenimiento.AnyAsync(tm => tm.IdEspecialidadRequerida == id, cancellationToken);

    public override async Task<Especialidad?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.Include(especialidad => especialidad.TecnicoEspecialidades)
            .ThenInclude(te => te.Tecnico)
            .SingleOrDefaultAsync(especialidad => especialidad.IdEspecialidad == id, cancellationToken);
        return result;
    }


    protected override Expression<Func<Especialidad, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEspecialidad == id;

    public async Task<IReadOnlyList<Especialidad>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdEspecialidad)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Especialidad>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdEspecialidad)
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

    public async Task<IReadOnlyList<Especialidad>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Nombre.Contains(name))
            .OrderBy(entity => entity.IdEspecialidad)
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
