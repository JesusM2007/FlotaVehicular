using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class CategoriaActivoRepository : ICategoriaActivoRepository
{
    private readonly AppDbContext _context;

    public CategoriaActivoRepository(AppDbContext context)
    {
        _context = context;
    }

    // Lecturas con AsNoTracking
    private IQueryable<CategoriaActivo> ReadQuery
        => _context.CategoriaActivo
            .AsNoTracking()
            // Incluimos la navegacion a Activo para que el mapper pueda
            // proyectar la cantidad y el listado resumido sin N+1.
            .Include(c => c.Activos);

    public Task<IReadOnlyList<CategoriaActivo>> GetAllAsync(CancellationToken cancellationToken = default)
        => ReadQuery.OrderBy(c => c.IdCategoriaActivo).ToListAsync(cancellationToken).ContinueWith(t => (IReadOnlyList<CategoriaActivo>)t.Result);

    public Task<CategoriaActivo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => ReadQuery.SingleOrDefaultAsync(c => c.IdCategoriaActivo == id, cancellationToken);

    // GetByIdAsync para actualizar: SIN AsNoTracking para que el ChangeTracker
    // detecte los cambios cuando se llame SaveChangesAsync.
    public async Task<CategoriaActivo?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _context.CategoriaActivo
            .Include(c => c.Activos)
            .SingleOrDefaultAsync(c => c.IdCategoriaActivo == id, cancellationToken);
        return response;
    }

    public Task<IReadOnlyList<CategoriaActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => ReadQuery.OrderByDescending(c => c.Nombre).ToListAsync(cancellationToken).ContinueWith(t => (IReadOnlyList<CategoriaActivo>)t.Result);

    public Task<IReadOnlyList<CategoriaActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => ReadQuery
            .OrderBy(c => c.IdCategoriaActivo)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<CategoriaActivo>)t.Result);

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _context.CategoriaActivo.CountAsync(cancellationToken);

    public Task<IReadOnlyList<CategoriaActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        name = name.Trim();
        return ReadQuery
            .Where(c => c.Nombre.Contains(name))
            .OrderBy(c => c.IdCategoriaActivo)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<CategoriaActivo>)t.Result);
    }

    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        description = description.Trim();
        return _context.CategoriaActivo
            .AnyAsync(c => c.Descripcion.Contains(description), cancellationToken);
    }

    // Verificacion de nombre unico (D10): 409 si ya existe.
    public Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default)
    {
        nombre = nombre.Trim();
        var query = _context.CategoriaActivo.Where(c => c.Nombre == nombre);
        if (excluirId.HasValue)
            query = query.Where(c => c.IdCategoriaActivo != excluirId.Value);
        return query.AnyAsync(cancellationToken);
    }

    // Escritura: IdCategoriaActivo es ValueGeneratedNever -> Max + 1
    public async Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        var lastId = await _context.CategoriaActivo
            .MaxAsync(c => (int?)c.IdCategoriaActivo, cancellationToken) ?? 0;
        entity.IdCategoriaActivo = lastId + 1;

        await _context.CategoriaActivo.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.CategoriaActivo
            .Include(c => c.Activos)
            .SingleOrDefaultAsync(c => c.IdCategoriaActivo == id, cancellationToken);

        if (entity is null)
            return false;

        if (entity.Activos.Any())
            return false; // El servicio ya valido, pero doble chequeo.

        _context.CategoriaActivo.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}