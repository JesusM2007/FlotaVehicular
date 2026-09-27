using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TecnicoEspecialidadRepository : Repository<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>, ITecnicoEspecialidadRepository
{
    public TecnicoEspecialidadRepository(AppDbContext context) : base(context)
    {
    }

    protected override (int IdTecnico, int IdEspecialidad) GetKey(TecnicoEspecialidad entity) => (entity.IdTecnico, entity.IdEspecialidad);

    protected override Expression<Func<TecnicoEspecialidad, bool>> CreateKeyPredicate((int IdTecnico, int IdEspecialidad) id)
        => entity => entity.IdTecnico == id.IdTecnico && entity.IdEspecialidad == id.IdEspecialidad;
}
