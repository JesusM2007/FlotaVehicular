using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.Exceptions;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;
using P.Domain.MaintenanceOrders;

namespace P.Infraestructure.Implementation;

public class ActivoRepository : Repository<Activo, int>, IActivoRepository
{
    private readonly AppDbContext _context;

    public async Task<IReadOnlyList<Activo>> GetParaEvaluacionPreventivaAsync(CancellationToken cancellationToken = default)
        => await _context.Activo.AsNoTracking()
            .Where(a => !a.Eliminado && (a.EstadoActivo.Nombre == "Operativo"
                || a.EstadoActivo.Nombre == "En Mantenimiento"))
            .Include(a => a.EstadoActivo)
            .Include(a => a.CategoriaActivo)
            .Include(a => a.LecturasUsoActivo.OrderByDescending(l => l.FechaLectura.Date)
                .ThenByDescending(l => l.IdLecturaUsoActivo).Take(1))
            .Include(a => a.OrdenesMantenimiento.Where(o => o.TipoMantenimiento.Modalidad == "Preventivo"
                && o.EstadoOrden.Nombre != EstadosOrden.Completada
                && o.EstadoOrden.Nombre != EstadosOrden.Rechazada
                && o.EstadoOrden.Nombre != EstadosOrden.Cancelada)).ThenInclude(o => o.TipoMantenimiento)
            .Include(a => a.OrdenesMantenimiento).ThenInclude(o => o.EstadoOrden)
            .AsSplitQuery().ToListAsync(cancellationToken);

    public ActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<LecturaUsoActivo> RegistrarLecturaAsync(
        LecturaUsoActivo lectura, CancellationToken cancellationToken = default)
    {
        // La comparación con la última lectura y la inserción se hacen en la misma transacción.
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var existe = await _context.Activo.AnyAsync(
            activo => activo.IdActivo == lectura.IdActivo && !activo.Eliminado, cancellationToken);
        if (!existe)
            throw new ResourceNotFoundException("No se encontró el activo.");

        var ultima = await OrdenarLecturas(_context.LecturaUsoActivo.AsNoTracking()
            .Where(item => item.IdActivo == lectura.IdActivo)).FirstOrDefaultAsync(cancellationToken);
        lectura.ValidarContra(ultima);

        lectura.IdLecturaUsoActivo = (await _context.LecturaUsoActivo
            .MaxAsync(item => (int?)item.IdLecturaUsoActivo, cancellationToken) ?? 0) + 1;
        _context.LecturaUsoActivo.Add(lectura);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return lectura;
    }

    public async Task<(IReadOnlyList<LecturaUsoActivo> Lecturas, int Total)> GetLecturasAsync(
        int idActivo, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.LecturaUsoActivo.AsNoTracking().Where(item => item.IdActivo == idActivo);
        var total = await query.CountAsync(cancellationToken);
        var lecturas = await OrdenarLecturas(query)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (lecturas, total);
    }

    private static IOrderedQueryable<LecturaUsoActivo> OrdenarLecturas(IQueryable<LecturaUsoActivo> query)
        => query.OrderByDescending(item => item.FechaLectura.Date)
            .ThenByDescending(item => item.IdLecturaUsoActivo);

    public override Task<Activo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => GetByIdAsync(id, null, cancellationToken);

    public async Task<Activo?> GetByIdAsync(int id, int? idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var result = await ReadQuery
            .Include(activo => activo.OrdenesMantenimiento
                .Where(orden => !idUsuarioSolicitante.HasValue || orden.IdUsuarioSolicitante == idUsuarioSolicitante.Value))
                .ThenInclude(orden => orden.TipoMantenimiento)
            .Include(activo => activo.OrdenesMantenimiento
                .Where(orden => !idUsuarioSolicitante.HasValue || orden.IdUsuarioSolicitante == idUsuarioSolicitante.Value))
                .ThenInclude(orden => orden.EstadoOrden)
            .SingleOrDefaultAsync(activo => activo.IdActivo == id, cancellationToken);
        return result;
    }

    // Escrituras: entidad rastreada, como GetForUpdateAsync de Product.
    public async Task<Activo?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _context.Activo
            .SingleOrDefaultAsync(activo => activo.IdActivo == id && !activo.Eliminado, cancellationToken);
        return result;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<HistorialEstadoActivo>> GetHistorialAsync(
        int idActivo, int pageNumber, int pageSize, int? idUsuarioSolicitante = null,
        CancellationToken cancellationToken = default)
        => await _context.HistorialEstadoActivo
            .AsNoTracking()
            .Where(historial => historial.IdActivo == idActivo)
            .Where(historial => !idUsuarioSolicitante.HasValue
                || (historial.OrdenMantenimiento != null
                    && historial.OrdenMantenimiento.IdUsuarioSolicitante == idUsuarioSolicitante.Value))
            .Include(historial => historial.Activo)
            .Include(historial => historial.EstadoAnterior)
            .Include(historial => historial.EstadoNuevo)
            .Include(historial => historial.Usuario)
            .Include(historial => historial.OrdenMantenimiento)
            .OrderByDescending(historial => historial.FechaCambio)
            .ThenByDescending(historial => historial.IdHistorialEstadoActivo)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<int> CountHistorialAsync(
        int idActivo, int? idUsuarioSolicitante = null,
        CancellationToken cancellationToken = default)
        => _context.HistorialEstadoActivo.CountAsync(
            historial => historial.IdActivo == idActivo
                && (!idUsuarioSolicitante.HasValue
                    || (historial.OrdenMantenimiento != null
                        && historial.OrdenMantenimiento.IdUsuarioSolicitante == idUsuarioSolicitante.Value)),
            cancellationToken);

    // Un COUNT por activo en SQL, sin cargar las órdenes de cada fila del listado.
    public async Task<Dictionary<int, int>> CountOrdenesByActivoAsync(int[] ids, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var result = await _context.OrdenMantenimiento
            .Where(orden => ids.Contains(orden.IdActivo))
            .Where(orden => !idUsuarioSolicitante.HasValue || orden.IdUsuarioSolicitante == idUsuarioSolicitante.Value)
            .GroupBy(orden => orden.IdActivo)
            .Select(grupo => new { IdActivo = grupo.Key, Cantidad = grupo.Count() })
            .ToDictionaryAsync(item => item.IdActivo, item => item.Cantidad, cancellationToken);
        return result;
    }

    public override async Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        // La clave no es identity (ValueGeneratedNever): se calcula Max + 1, contando tambien los dados de baja.
        var lastId = await _context.Activo
            .MaxAsync(activo => (int?)activo.IdActivo, cancellationToken) ?? 0;
        entity.IdActivo = lastId + 1;

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public Task<bool> CodigoExistsAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default)
        => _context.Activo.AnyAsync(
            activo => activo.Codigo == codigo && (excluirId == null || activo.IdActivo != excluirId),
            cancellationToken);

    public Task<bool> CategoriaActivoExistsAsync(int idCategoriaActivo, CancellationToken cancellationToken = default)
        => _context.CategoriaActivo.AnyAsync(categoria => categoria.IdCategoriaActivo == idCategoriaActivo, cancellationToken);

    public async Task<int?> GetIdEstadoPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        => await _context.EstadoActivo
            .Where(estado => estado.Nombre == nombre)
            .Select(estado => (int?)estado.IdEstadoActivo)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<ResultadoCambioEstadoActivo> GuardarEstadoAdministrativoAsync(
        int id, int idEstado, int idUsuario, bool bajaLogica, string? observacion,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        var activo = await _context.Activo
            .FromSqlInterpolated($"SELECT * FROM [Activo] WITH (UPDLOCK, HOLDLOCK) WHERE [IdActivo] = {id}")
            .SingleOrDefaultAsync(a => !a.Eliminado, cancellationToken);
        if (activo is null)
            return ResultadoCambioEstadoActivo.NoEncontrado;

        string[] estadosFinales = [EstadosOrden.Completada, EstadosOrden.Rechazada, EstadosOrden.Cancelada];
        if (await _context.OrdenMantenimiento.AnyAsync(o => o.IdActivo == id
            && (bajaLogica || !estadosFinales.Contains(o.EstadoOrden.Nombre)), cancellationToken))
            return ResultadoCambioEstadoActivo.TieneOrdenes;

        if (!bajaLogica && activo.IdEstadoActivo == idEstado)
            return ResultadoCambioEstadoActivo.Guardado;

        var fecha = DateTime.UtcNow;
        var ultimoId = await _context.HistorialEstadoActivo
            .FromSqlRaw("SELECT TOP (1) * FROM [HistorialEstadoActivo] WITH (UPDLOCK, HOLDLOCK) ORDER BY [IdHistorialEstadoActivo] DESC")
            .Select(h => (int?)h.IdHistorialEstadoActivo)
            .SingleOrDefaultAsync(cancellationToken);
        _context.HistorialEstadoActivo.Add(new HistorialEstadoActivo
        {
            IdHistorialEstadoActivo = (ultimoId ?? 0) + 1,
            IdActivo = id,
            IdEstadoAnterior = activo.IdEstadoActivo,
            IdEstadoNuevo = idEstado,
            IdUsuario = idUsuario,
            FechaCambio = fecha,
            Observacion = observacion
        });
        activo.IdEstadoActivo = idEstado;
        if (bajaLogica)
        {
            activo.Eliminado = true;
            activo.FechaBaja = fecha;
        }
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ResultadoCambioEstadoActivo.Guardado;
    }

    protected override int GetKey(Activo entity) => entity.IdActivo;

    protected override Expression<Func<Activo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdActivo == id;

    // Las listas muestran el nombre de la categoria y del estado, y la margen de aviso
    // de la categoria: lo que necesita ActivoListDto.
    protected override IQueryable<Activo> ReadQuery
        => base.ReadQuery
            .Where(entity => !entity.Eliminado)
            .Include(entity => entity.CategoriaActivo)
            .Include(entity => entity.LecturasUsoActivo.OrderByDescending(l => l.FechaLectura.Date)
                .ThenByDescending(l => l.IdLecturaUsoActivo).Take(1))
            .Include(entity => entity.EstadoActivo);

    public async Task<IReadOnlyList<Activo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Nombre)
            .ThenBy(entity => entity.IdActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<(IReadOnlyList<Activo> Activos, int Total)> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idCategoriaActivo = null, int? idEstadoActivo = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var query = ReadQuery;
        if (idCategoriaActivo.HasValue)
            query = query.Where(activo => activo.IdCategoriaActivo == idCategoriaActivo.Value);
        if (idEstadoActivo.HasValue)
            query = query.Where(activo => activo.IdEstadoActivo == idEstadoActivo.Value);

        var total = await query.CountAsync(cancellationToken);
        var activos = await query.OrderBy(activo => activo.IdActivo)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (activos, total);
    }

    public async Task<IReadOnlyList<CategoriaFiltroActivoDto>> GetCategoriasDisponiblesAsync(CancellationToken cancellationToken = default)
        => await _context.Activo.AsNoTracking()
            .Where(activo => !activo.Eliminado)
            .Select(activo => new { activo.IdCategoriaActivo, activo.CategoriaActivo.Nombre })
            .Distinct()
            .OrderBy(categoria => categoria.Nombre).ThenBy(categoria => categoria.IdCategoriaActivo)
            .Select(categoria => new CategoriaFiltroActivoDto(categoria.IdCategoriaActivo, categoria.Nombre))
            .ToListAsync(cancellationToken);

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
