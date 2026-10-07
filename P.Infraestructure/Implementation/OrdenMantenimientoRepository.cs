using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class OrdenMantenimientoRepository : Repository<OrdenMantenimiento, int>, IOrdenMantenimientoRepository
{
    private readonly AppDbContext _context;

    public OrdenMantenimientoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(OrdenMantenimiento entity) => entity.IdOrdenMantenimiento;

    protected override Expression<Func<OrdenMantenimiento, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdOrdenMantenimiento == id;

    // Las listas muestran nombres de Activo, TipoMantenimiento, EstadoOrden y UsuarioSolicitante:
    // el Include es lo que necesita OrdenMantenimientoListDto.
    protected override IQueryable<OrdenMantenimiento> ReadQuery
        => base.ReadQuery
            .Include(entity => entity.Activo)
            .Include(entity => entity.TipoMantenimiento)
            .Include(entity => entity.EstadoOrden)
            .Include(entity => entity.UsuarioSolicitante);

    // Detalle: carga anticipada (Eager Loading) de todas las ramas que anida OrdenMantenimientoDetailDto.
    // Tres colecciones en la misma consulta: AsSplitQuery evita la explosion cartesiana.
    public override async Task<OrdenMantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Include(entity => entity.OrdenTecnicos)
                .ThenInclude(ot => ot.Tecnico)
            .Include(entity => entity.RepuestosUtilizados)
                .ThenInclude(ru => ru.DetallesRepuestoOrden)
                .ThenInclude(d => d.Repuesto)
            .Include(entity => entity.HistorialesEstadoOrden)
                .ThenInclude(h => h.EstadoAnterior)
            .Include(entity => entity.HistorialesEstadoOrden)
                .ThenInclude(h => h.EstadoNuevo)
            .AsSplitQuery()
            .SingleOrDefaultAsync(CreateKeyPredicate(id), cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.Codigo)
            .ThenBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdOrdenMantenimiento)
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

    public async Task<IReadOnlyList<OrdenMantenimiento>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        codigo = codigo.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Codigo.Contains(codigo))
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdActivo == idActivo)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdTipoMantenimiento == idTipoMantenimiento)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEstadoOrden == idEstadoOrden)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdUsuarioSolicitante == idUsuarioSolicitante)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.CostoTotal >= price)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.CostoTotal)
            .ThenBy(entity => entity.IdOrdenMantenimiento)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
