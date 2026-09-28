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
}
