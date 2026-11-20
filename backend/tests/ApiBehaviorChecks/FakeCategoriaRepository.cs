using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

public sealed class FakeCategoriaRepository : ICategoriaActivoRepository
{
    private readonly Dictionary<int, CategoriaActivo> _items = new();
    public int Writes { get; private set; }

    // Los listados no traen activos: el servicio debe pedir el conteo agregado.
    private static CategoriaActivo WithoutActivos(CategoriaActivo item) => item with { Activos = new List<Activo>() };
    public Task<IReadOnlyList<CategoriaActivo>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<CategoriaActivo>>(_items.Values.Select(WithoutActivos).ToList());
    public Task<CategoriaActivo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_items.GetValueOrDefault(id));
    public Task<IReadOnlyList<CategoriaActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => GetAllAsync(cancellationToken);
    public Task<IReadOnlyList<CategoriaActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<CategoriaActivo>>(_items.Values.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(WithoutActivos).ToList());
    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(_items.Count);
    public Task<IReadOnlyList<CategoriaActivo>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<CategoriaActivo>>(_items.Values.Where(c => c.Nombre.Contains(name)).Select(WithoutActivos).ToList());
    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Task.FromResult(_items.Values.Any(c => c.Descripcion.Contains(description)));
    public Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(_items.Values.Any(c => c.IdCategoriaActivo != excluirId && c.Nombre == nombre.Trim()));
    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(_items.ContainsKey(id));
    public Task<bool> HasActivosAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_items.GetValueOrDefault(id)?.Activos.Count > 0);
    public Task<int> CountActivosAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_items.GetValueOrDefault(id)?.Activos.Count ?? 0);
    public Task<IReadOnlyDictionary<int, int>> CountActivosByCategoriaAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyDictionary<int, int>>(_items.Values.Where(c => ids.Contains(c.IdCategoriaActivo) && c.Activos.Any())
            .ToDictionary(c => c.IdCategoriaActivo, c => c.Activos.Count));
    public Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        entity.IdCategoriaActivo = _items.Keys.DefaultIfEmpty(0).Max() + 1;
        _items.Add(entity.IdCategoriaActivo, entity);
        Writes++;
        return Task.FromResult(entity);
    }
    public Task UpdateAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        // EF actualiza las columnas de la categoría; las FK de activos no forman parte del DTO.
        entity.Activos = _items[entity.IdCategoriaActivo].Activos;
        _items[entity.IdCategoriaActivo] = entity;
        Writes++;
        return Task.CompletedTask;
    }
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Writes++;
        return Task.FromResult(_items.Remove(id));
    }
    public void AddActivo(int id)
    {
        _items[id].Activos.Add(new Activo { IdActivo = 1, Codigo = "ACT-TEST", Nombre = "Equipo",
            EstadoActivo = new EstadoActivo { Nombre = "Operativo" } });
    }
}
