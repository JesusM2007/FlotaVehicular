using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestosUtilizadosRepository : Repository<RepuestosUtilizados, int>, IRepuestosUtilizadosRepository
{
    private readonly AppDbContext _context;

    public RepuestosUtilizadosRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(RepuestosUtilizados entity) => entity.IdRepuestosUtilizados;

    protected override Expression<Func<RepuestosUtilizados, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestosUtilizados == id;
}
