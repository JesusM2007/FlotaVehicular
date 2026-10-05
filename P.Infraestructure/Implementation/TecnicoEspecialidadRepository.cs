using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TecnicoEspecialidadRepository : Repository<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>, ITecnicoEspecialidadRepository
{
    private readonly AppDbContext _context;

    public TecnicoEspecialidadRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<TecnicoEspecialidad> AddAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override (int IdTecnico, int IdEspecialidad) GetKey(TecnicoEspecialidad entity) => (entity.IdTecnico, entity.IdEspecialidad);

    protected override Expression<Func<TecnicoEspecialidad, bool>> CreateKeyPredicate((int IdTecnico, int IdEspecialidad) id)
        => entity => entity.IdTecnico == id.IdTecnico && entity.IdEspecialidad == id.IdEspecialidad;

    public async Task<IReadOnlyList<TecnicoEspecialidad>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaObtencion)
            .ThenBy(entity => entity.IdTecnico)
            .ThenBy(entity => entity.IdEspecialidad)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidad>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdTecnico)
            .ThenBy(entity => entity.IdEspecialidad)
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

    public async Task<IReadOnlyList<TecnicoEspecialidad>> FindByNivelCertificacionAsync(string nivelCertificacion, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nivelCertificacion);
        nivelCertificacion = nivelCertificacion.Trim();

        var response = await ReadQuery
            .Where(entity => entity.NivelCertificacion.Contains(nivelCertificacion))
            .OrderBy(entity => entity.IdTecnico)
            .ThenBy(entity => entity.IdEspecialidad)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidad>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdTecnico == idTecnico)
            .OrderBy(entity => entity.IdTecnico)
            .ThenBy(entity => entity.IdEspecialidad)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidad>> GetByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdEspecialidad == idEspecialidad)
            .OrderBy(entity => entity.IdTecnico)
            .ThenBy(entity => entity.IdEspecialidad)
            .ToListAsync(cancellationToken);
        return response;
    }
}
