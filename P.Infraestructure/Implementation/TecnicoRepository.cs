using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TecnicoRepository : Repository<Tecnico, int>, ITecnicoRepository
{
    private readonly AppDbContext _context;

    public TecnicoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Tecnico> AddAsync(Tecnico entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Tecnico entity) => entity.IdTecnico;

    protected override Expression<Func<Tecnico, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdTecnico == id;
}
