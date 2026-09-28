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
}
