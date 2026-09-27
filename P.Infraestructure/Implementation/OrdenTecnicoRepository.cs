using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class OrdenTecnicoRepository : Repository<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>, IOrdenTecnicoRepository
{
    public OrdenTecnicoRepository(AppDbContext context) : base(context)
    {
    }

    protected override (int IdOrdenMantenimiento, int IdTecnico) GetKey(OrdenTecnico entity) => (entity.IdOrdenMantenimiento, entity.IdTecnico);

    protected override Expression<Func<OrdenTecnico, bool>> CreateKeyPredicate((int IdOrdenMantenimiento, int IdTecnico) id)
        => entity => entity.IdOrdenMantenimiento == id.IdOrdenMantenimiento && entity.IdTecnico == id.IdTecnico;
}
