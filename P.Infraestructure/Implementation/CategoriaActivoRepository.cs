using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Application.Interfaces.Repositories;

namespace P.Infraestructure.Implementation;

public class CategoriaActivoRepository : ICategoriaActivoRepository
{
    private readonly AppDbContext _context;

    public CategoriaActivoRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<CategoriaActivo> ReadQuery => _context.CategoriaActivo.AsNoTracking();

    public async Task<IReadOnlyList<CategoriaActivo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.OrderBy(c => c.IdCategoriaActivo).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<CategoriaActivo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery
            .Include(c => c.Activos.Where(a => !a.Eliminado)).ThenInclude(a => a.EstadoActivo)
            .SingleOrDefaultAsync(c => c.IdCategoriaActivo == id, cancellationToken);
        return result;
    }

    public async Task<IReadOnlyList<CategoriaActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.OrderByDescending(c => c.Nombre)
            .ThenBy(c => c.IdCategoriaActivo).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<IReadOnlyList<CategoriaActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery.OrderBy(c => c.IdCategoriaActivo)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.CategoriaActivo.CountAsync(cancellationToken);
        return result;
    }

    // GROUP BY y COUNT se ejecutan en SQL, sin cargar los activos de cada lista.
    public async Task<IReadOnlyDictionary<int, int>> CountActivosByCategoriaAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
    {
        var result = await _context.Activo.Where(a => !a.Eliminado && ids.Contains(a.IdCategoriaActivo))
            .GroupBy(a => a.IdCategoriaActivo)
            .Select(group => new { Id = group.Key, Cantidad = group.Count() })
            .ToDictionaryAsync(item => item.Id, item => item.Cantidad, cancellationToken);
        return result;
    }

    public async Task<int> CountActivosAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Activo.CountAsync(a => !a.Eliminado && a.IdCategoriaActivo == id, cancellationToken);
        return result;
    }

    public async Task<IReadOnlyList<CategoriaActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        name = name.Trim();
        var result = await ReadQuery.Where(c => c.Nombre.Contains(name))
            .OrderBy(c => c.IdCategoriaActivo).ToListAsync(cancellationToken);
        return result;
    }

    public async Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        description = description.Trim();
        var result = await _context.CategoriaActivo.AnyAsync(c => c.Descripcion.Contains(description), cancellationToken);
        return result;
    }

    public async Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default)
    {
        nombre = nombre.Trim();
        var query = _context.CategoriaActivo.Where(c => c.Nombre == nombre);
        if (excluirId.HasValue)
            query = query.Where(c => c.IdCategoriaActivo != excluirId.Value);
        var result = await query.AnyAsync(cancellationToken);
        return result;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.CategoriaActivo.AnyAsync(c => c.IdCategoriaActivo == id, cancellationToken);
        return result;
    }

    // Incluye los activos dados de baja a proposito: siguen en la tabla y la FK (Restrict) impide borrar la categoria.
    public async Task<bool> HasActivosAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Activo.AnyAsync(a => a.IdCategoriaActivo == id, cancellationToken);
        return result;
    }

    public async Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        var lastId = await _context.CategoriaActivo.MaxAsync(c => (int?)c.IdCategoriaActivo, cancellationToken) ?? 0;
        entity.IdCategoriaActivo = lastId + 1;
        await _context.CategoriaActivo.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        _context.CategoriaActivo.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var rows = await _context.CategoriaActivo.Where(c => c.IdCategoriaActivo == id)
            .ExecuteDeleteAsync(cancellationToken);
        return rows > 0;
    }
}
