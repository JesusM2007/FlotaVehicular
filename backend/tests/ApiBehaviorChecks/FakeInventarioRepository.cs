using P.Domain.Entities;
using P.Domain.DTO;
using P.Infraestructure.Interfaces;

public sealed class FakeInventarioData
{
    public Dictionary<int, Repuesto> Repuestos { get; } = new();
    public Dictionary<int, Proveedor> Proveedores { get; } = new();
    public List<RepuestoProveedor> Relaciones { get; } = new();
    public HashSet<int> ConUsos { get; } = new();
    public HashSet<int> ConPendientes { get; } = new();
    public int Writes { get; set; }

    public Repuesto? GetRepuesto(int id)
    {
        if (!Repuestos.TryGetValue(id, out var repuesto)) return null;
        return repuesto with { RepuestoProveedores = Relaciones.Where(r => r.IdRepuesto == id)
            .Select(r => r with { Proveedor = Proveedores[r.IdProveedor] }).ToList() };
    }
}

public sealed class FakeRepuestoRepository(FakeInventarioData data) : IRepuestoRepository
{
    public Task<Dictionary<int, int>> CountProveedoresByRepuestoAsync(int[] ids, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Relaciones.Where(r => ids.Contains(r.IdRepuesto))
            .GroupBy(r => r.IdRepuesto).ToDictionary(g => g.Key, g => g.Count()));

    public Task<IReadOnlyList<Repuesto>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Repuesto>>(data.Repuestos.Values.ToList());
    public Task<Repuesto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (data) return Task.FromResult(data.GetRepuesto(id));
    }
    public Task<bool> RegistrarEntradaStockAsync(int id, decimal cantidad, CancellationToken cancellationToken = default)
        => EntradaStockChecks.EjecutarActualizacionAsync(data, id, cantidad, cancellationToken);
    public Task<IReadOnlyList<Repuesto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Repuesto>>(data.Repuestos.Values.OrderByDescending(r => r.Nombre).ToList());
    public Task<(IReadOnlyList<Repuesto> Repuestos, int Total)> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, bool stockBajo = false)
    {
        var filtrados = stockBajo ? StockBajo() : data.Repuestos.Values.OrderBy(r => r.IdRepuesto);
        IReadOnlyList<Repuesto> pagina = filtrados.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((pagina, filtrados.Count()));
    }
    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(data.Repuestos.Count);
    public Task<IReadOnlyList<Repuesto>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Repuesto>>(data.Repuestos.Values.Where(r => r.Nombre.Contains(name)).ToList());
    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Repuestos.Values.Any(r => r.Descripcion.Contains(description)));
    public Task<bool> CodigoExisteAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Repuestos.Values.Any(r => r.IdRepuesto != excluirId && string.Equals(r.Codigo, codigo, StringComparison.OrdinalIgnoreCase)));
    public Task<bool> HasUsoEnOrdenesAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.ConUsos.Contains(id) || data.ConPendientes.Contains(id));
    private IOrderedEnumerable<Repuesto> StockBajo() => data.Repuestos.Values.Where(r => r.StockActual < r.StockMinimo)
        .OrderBy(r => r.Codigo).ThenBy(r => r.IdRepuesto);
    public Task<IReadOnlyList<Repuesto>> GetStockBajoAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Repuesto>>(StockBajo().ToList());
    public Task AsociarProveedorAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default)
    {
        data.Relaciones.Add(relacion);
        data.Writes++;
        return Task.CompletedTask;
    }
    public Task<bool> ActualizarCondicionesAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default)
    {
        var index = data.Relaciones.FindIndex(r => r.IdRepuesto == relacion.IdRepuesto && r.IdProveedor == relacion.IdProveedor);
        if (index < 0) return Task.FromResult(false);
        data.Relaciones[index] = relacion;
        data.Writes++;
        return Task.FromResult(true);
    }
    public Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default)
    {
        entity.IdRepuesto = data.Repuestos.Keys.DefaultIfEmpty(0).Max() + 1;
        data.Repuestos.Add(entity.IdRepuesto, entity);
        data.Writes++;
        return Task.FromResult(entity);
    }
    public Task<bool> UpdateAsync(Repuesto entity, CancellationToken cancellationToken = default)
    {
        if (!data.Repuestos.ContainsKey(entity.IdRepuesto)) return Task.FromResult(false);
        data.Repuestos[entity.IdRepuesto] = entity;
        data.Writes++;
        return Task.FromResult(true);
    }
    public async Task<CambioStock?> ActualizarConStockAsync(Repuesto entity, CancellationToken cancellationToken = default)
    {
        if (!data.Repuestos.TryGetValue(entity.IdRepuesto, out var anterior)) return null;
        await UpdateAsync(entity, cancellationToken);
        return new CambioStock(entity.IdRepuesto, entity.Codigo, entity.Nombre,
            anterior.StockActual, entity.StockActual, anterior.StockMinimo, entity.StockMinimo);
    }
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!data.Repuestos.Remove(id)) return Task.FromResult(false);
        data.Relaciones.RemoveAll(r => r.IdRepuesto == id);
        data.Writes++;
        return Task.FromResult(true);
    }
}

public sealed class FakeProveedorRepository(FakeInventarioData data) : IProveedorRepository
{
    public Task<IReadOnlyList<Proveedor>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Proveedor>>(data.Proveedores.Values.ToList());
    public Task<Proveedor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(data.Proveedores.TryGetValue(id, out var proveedor)
            ? proveedor with { RepuestoProveedores = data.Relaciones.Where(r => r.IdProveedor == id)
                .Select(r => r with { Repuesto = data.Repuestos[r.IdRepuesto] }).ToList() }
            : null);
    public Task<IReadOnlyList<Proveedor>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Proveedor>>(data.Proveedores.Values.OrderByDescending(p => p.Nombre).ToList());
    public Task<IReadOnlyList<Proveedor>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Proveedor>>(data.Proveedores.Values.OrderBy(p => p.IdProveedor).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList());
    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(data.Proveedores.Count);
    public Task<IReadOnlyList<Proveedor>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Proveedor>>(data.Proveedores.Values.Where(p => p.Nombre.Contains(name)).ToList());
    public Task<Proveedor> AddAsync(Proveedor entity, CancellationToken cancellationToken = default)
    {
        entity.IdProveedor = data.Proveedores.Keys.DefaultIfEmpty(0).Max() + 1;
        data.Proveedores.Add(entity.IdProveedor, entity);
        data.Writes++;
        return Task.FromResult(entity);
    }
    public Task<bool> UpdateAsync(Proveedor entity, CancellationToken cancellationToken = default)
    {
        if (!data.Proveedores.ContainsKey(entity.IdProveedor)) return Task.FromResult(false);
        data.Proveedores[entity.IdProveedor] = entity;
        data.Writes++;
        return Task.FromResult(true);
    }
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!data.Proveedores.Remove(id)) return Task.FromResult(false);
        data.Relaciones.RemoveAll(r => r.IdProveedor == id);
        data.Writes++;
        return Task.FromResult(true);
    }
}
