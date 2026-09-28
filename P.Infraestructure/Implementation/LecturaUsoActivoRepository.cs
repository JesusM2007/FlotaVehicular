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
}
