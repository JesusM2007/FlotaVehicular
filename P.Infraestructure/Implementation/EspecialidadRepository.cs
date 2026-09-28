using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EspecialidadRepository : Repository<Especialidad, int>, IEspecialidadRepository
{
    private readonly AppDbContext _context;

    public EspecialidadRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Especialidad> AddAsync(Especialidad entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Especialidad entity) => entity.IdEspecialidad;

    protected override Expression<Func<Especialidad, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEspecialidad == id;
}
