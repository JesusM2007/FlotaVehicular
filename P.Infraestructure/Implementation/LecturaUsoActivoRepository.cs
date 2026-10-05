using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class LecturaUsoActivoRepository : Repository<LecturaUsoActivo, int>, ILecturaUsoActivoRepository
{
    private readonly AppDbContext _context;

    public LecturaUsoActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(LecturaUsoActivo entity) => entity.IdLecturaUsoActivo;

    protected override Expression<Func<LecturaUsoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdLecturaUsoActivo == id;

    public async Task<IReadOnlyList<LecturaUsoActivo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaLectura)
            .ThenBy(entity => entity.IdLecturaUsoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<LecturaUsoActivo>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdLecturaUsoActivo)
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

    public async Task<IReadOnlyList<LecturaUsoActivo>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdActivo == idActivo)
            .OrderBy(entity => entity.IdLecturaUsoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<LecturaUsoActivo>> GetByUsuarioRegistroAsync(int idUsuarioRegistro, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdUsuarioRegistro == idUsuarioRegistro)
            .OrderBy(entity => entity.IdLecturaUsoActivo)
            .ToListAsync(cancellationToken);
        return response;
    }
}
