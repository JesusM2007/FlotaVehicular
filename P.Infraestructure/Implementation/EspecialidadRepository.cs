using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EspecialidadRepository : Repository<Especialidad, int>, IEspecialidadRepository
{
    public EspecialidadRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Especialidad entity) => entity.IdEspecialidad;

    protected override Expression<Func<Especialidad, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEspecialidad == id;
}
