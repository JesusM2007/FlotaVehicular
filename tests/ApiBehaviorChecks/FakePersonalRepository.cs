using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

public sealed class FakePersonalData
{
    public Dictionary<int, Tecnico> Tecnicos { get; } = new();
    public Dictionary<int, Especialidad> Especialidades { get; } = new();
    public List<TecnicoEspecialidad> Relaciones { get; } = new();
    public HashSet<int> TecnicosConOrdenes { get; } = new();
    public int Writes { get; set; }

    public Tecnico? GetTecnico(int id)
    {
        if (!Tecnicos.TryGetValue(id, out var tecnico)) return null;
        return tecnico with { TecnicoEspecialidades = Relaciones.Where(r => r.IdTecnico == id)
            .Select(r => r with { Especialidad = Especialidades[r.IdEspecialidad] }).ToList() };
    }
}

public sealed class FakeTecnicoRepository(FakePersonalData data) : ITecnicoRepository
{
    public Task<(IEnumerable<Tecnico> Items, int TotalRecords)> SearchAsync(TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var filtered = data.Tecnicos.Values.Where(t =>
            (string.IsNullOrWhiteSpace(search.Name) || t.NombreCompleto.Contains(search.Name))
            && (!search.IdEspecialidad.HasValue || data.Relaciones.Any(r => r.IdTecnico == t.IdTecnico && r.IdEspecialidad == search.IdEspecialidad.Value))
            && (!search.Disponible.HasValue || t.Disponible == search.Disponible.Value)).ToList();

        var descending = search.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var byTariff = search.SortBy.Equals("tarifa", StringComparison.OrdinalIgnoreCase);
        IEnumerable<Tecnico> ordered = byTariff
            ? descending ? filtered.OrderByDescending(t => t.TarifaHora).ThenBy(t => t.IdTecnico)
                : filtered.OrderBy(t => t.TarifaHora).ThenBy(t => t.IdTecnico)
            : descending ? filtered.OrderByDescending(t => t.NombreCompleto).ThenBy(t => t.IdTecnico)
                : filtered.OrderBy(t => t.NombreCompleto).ThenBy(t => t.IdTecnico);

        return Task.FromResult((ordered.Skip((search.PageNumber - 1) * search.PageSize).Take(search.PageSize), filtered.Count));
    }

    public Task<Dictionary<int, int>> CountEspecialidadesByTecnicoAsync(int[] ids, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Relaciones.Where(r => ids.Contains(r.IdTecnico))
            .GroupBy(r => r.IdTecnico).ToDictionary(g => g.Key, g => g.Count()));

    public Task<IReadOnlyList<Tecnico>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.ToList());
    public Task<Tecnico?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.GetTecnico(id));
    public Task<IReadOnlyList<Tecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.OrderByDescending(t => t.NombreCompleto).ToList());
    public Task<IReadOnlyList<Tecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.OrderBy(t => t.IdTecnico).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList());
    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(data.Tecnicos.Count);
    public Task<IReadOnlyList<Tecnico>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.Where(t => t.NombreCompleto.Contains(name)).ToList());
    public Task<IReadOnlyList<Tecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.Where(t => t.Activo && t.TarifaHora >= price).ToList());
    public Task<IReadOnlyList<Tecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.Where(t => t.Activo).OrderByDescending(t => t.TarifaHora).Take(10).ToList());
    public Task<bool> IdentificacionExisteAsync(string identificacion, int? excluirId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Tecnicos.Values.Any(t => t.IdTecnico != excluirId && string.Equals(t.Identificacion, identificacion, StringComparison.OrdinalIgnoreCase)));
    public Task<bool> HasOrdenesAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.TecnicosConOrdenes.Contains(id));
    public Task<IReadOnlyList<Tecnico>> GetDisponiblesByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Tecnico>>(data.Tecnicos.Values.Where(t => t.Activo && t.Disponible
            && data.Relaciones.Any(r => r.IdTecnico == t.IdTecnico && r.IdEspecialidad == idEspecialidad)).OrderBy(t => t.NombreCompleto).ToList());
    public Task<bool> TieneEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Relaciones.Any(r => r.IdTecnico == id && r.IdEspecialidad == idEspecialidad));
    public Task AsociarEspecialidadAsync(TecnicoEspecialidad relacion, CancellationToken cancellationToken = default)
    {
        data.Relaciones.Add(relacion);
        data.Writes++;
        return Task.CompletedTask;
    }
    public Task<bool> DesasociarEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var removed = data.Relaciones.RemoveAll(r => r.IdTecnico == id && r.IdEspecialidad == idEspecialidad) > 0;
        if (removed) data.Writes++;
        return Task.FromResult(removed);
    }
    public Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default)
    {
        entity.IdTecnico = data.Tecnicos.Keys.DefaultIfEmpty(0).Max() + 1;
        data.Tecnicos.Add(entity.IdTecnico, entity);
        data.Writes++;
        return Task.FromResult(entity);
    }
    public Task<bool> UpdateAsync(Tecnico entity, CancellationToken cancellationToken = default)
    {
        if (!data.Tecnicos.ContainsKey(entity.IdTecnico)) return Task.FromResult(false);
        data.Tecnicos[entity.IdTecnico] = entity;
        data.Writes++;
        return Task.FromResult(true);
    }
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!data.Tecnicos.Remove(id)) return Task.FromResult(false);
        data.Relaciones.RemoveAll(r => r.IdTecnico == id);
        data.Writes++;
        return Task.FromResult(true);
    }
}

public sealed class FakeEspecialidadRepository(FakePersonalData data) : IEspecialidadRepository
{
    public Task<IReadOnlyList<Especialidad>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Especialidad>>(data.Especialidades.Values.ToList());
    public Task<Especialidad?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Especialidades.TryGetValue(id, out var especialidad)
            ? especialidad with { TecnicoEspecialidades = data.Relaciones.Where(r => r.IdEspecialidad == id)
                .Select(r => r with { Tecnico = data.Tecnicos[r.IdTecnico] }).ToList() }
            : null);
    public Task<IReadOnlyList<Especialidad>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Especialidad>>(data.Especialidades.Values.OrderByDescending(e => e.Nombre).ToList());
    public Task<IReadOnlyList<Especialidad>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Especialidad>>(data.Especialidades.Values.OrderBy(e => e.IdEspecialidad).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList());
    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(data.Especialidades.Count);
    public Task<IReadOnlyList<Especialidad>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Especialidad>>(data.Especialidades.Values.Where(e => e.Nombre.Contains(name)).ToList());
    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Especialidades.Values.Any(e => e.Descripcion.Contains(description)));
    public Task<bool> NombreExisteAsync(string nombre, int? excluirId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Especialidades.Values.Any(e => e.IdEspecialidad != excluirId && string.Equals(e.Nombre, nombre, StringComparison.OrdinalIgnoreCase)));
    public Task<bool> HasReferencesAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Relaciones.Any(r => r.IdEspecialidad == id));
    public Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default)
    {
        entity.IdEspecialidad = data.Especialidades.Keys.DefaultIfEmpty(0).Max() + 1;
        data.Especialidades.Add(entity.IdEspecialidad, entity);
        data.Writes++;
        return Task.FromResult(entity);
    }
    public Task<bool> UpdateAsync(Especialidad entity, CancellationToken cancellationToken = default)
    {
        if (!data.Especialidades.ContainsKey(entity.IdEspecialidad)) return Task.FromResult(false);
        data.Especialidades[entity.IdEspecialidad] = entity;
        data.Writes++;
        return Task.FromResult(true);
    }
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!data.Especialidades.Remove(id)) return Task.FromResult(false);
        data.Relaciones.RemoveAll(r => r.IdEspecialidad == id);
        data.Writes++;
        return Task.FromResult(true);
    }
}
