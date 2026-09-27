using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class EstadoActivoRepository : Repository<EstadoActivo, int>, IEstadoActivoRepository
{
    public EstadoActivoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(EstadoActivo entity) => entity.IdEstadoActivo;

    protected override Expression<Func<EstadoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdEstadoActivo == id;
}
