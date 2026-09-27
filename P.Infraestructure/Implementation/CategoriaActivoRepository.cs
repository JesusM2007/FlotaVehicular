using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class CategoriaActivoRepository : Repository<CategoriaActivo, int>, ICategoriaActivoRepository
{
    public CategoriaActivoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(CategoriaActivo entity) => entity.IdCategoriaActivo;

    protected override Expression<Func<CategoriaActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdCategoriaActivo == id;
}
