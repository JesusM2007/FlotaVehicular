using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class RepuestosUtilizadosRepository : Repository<RepuestosUtilizados, int>, IRepuestosUtilizadosRepository
{
    public RepuestosUtilizadosRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(RepuestosUtilizados entity) => entity.IdRepuestosUtilizados;

    protected override Expression<Func<RepuestosUtilizados, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdRepuestosUtilizados == id;
}
