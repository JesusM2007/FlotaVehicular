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
}
