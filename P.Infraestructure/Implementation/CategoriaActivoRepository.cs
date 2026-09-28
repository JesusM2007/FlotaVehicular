using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class CategoriaActivoRepository : Repository<CategoriaActivo, int>, ICategoriaActivoRepository
{
    private readonly AppDbContext _context;

    public CategoriaActivoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(CategoriaActivo entity) => entity.IdCategoriaActivo;

    protected override Expression<Func<CategoriaActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdCategoriaActivo == id;
}
