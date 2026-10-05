using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class OrdenTecnicoRepository : Repository<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>, IOrdenTecnicoRepository
{
    private readonly AppDbContext _context;

    public OrdenTecnicoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<OrdenTecnico> AddAsync(OrdenTecnico entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override (int IdOrdenMantenimiento, int IdTecnico) GetKey(OrdenTecnico entity) => (entity.IdOrdenMantenimiento, entity.IdTecnico);

    protected override Expression<Func<OrdenTecnico, bool>> CreateKeyPredicate((int IdOrdenMantenimiento, int IdTecnico) id)
        => entity => entity.IdOrdenMantenimiento == id.IdOrdenMantenimiento && entity.IdTecnico == id.IdTecnico;

    public async Task<IReadOnlyList<OrdenTecnico>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaAsignacion)
            .ThenBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenTecnico>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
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

    public async Task<IReadOnlyList<OrdenTecnico>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdOrdenMantenimiento == idOrdenMantenimiento)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenTecnico>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdTecnico == idTecnico)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenTecnico>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        var response = await ReadQuery
            .Where(entity => entity.TarifaHoraAplicada >= price)
            .OrderBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<OrdenTecnico>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.TarifaHoraAplicada)
            .ThenBy(entity => entity.IdOrdenMantenimiento)
            .ThenBy(entity => entity.IdTecnico)
            .Take(10)
            .ToListAsync(cancellationToken);
        return response;
    }
}
