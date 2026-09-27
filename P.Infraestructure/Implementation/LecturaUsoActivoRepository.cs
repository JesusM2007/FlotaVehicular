using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class LecturaUsoActivoRepository : Repository<LecturaUsoActivo, int>, ILecturaUsoActivoRepository
{
    public LecturaUsoActivoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(LecturaUsoActivo entity) => entity.IdLecturaUsoActivo;

    protected override Expression<Func<LecturaUsoActivo, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdLecturaUsoActivo == id;
}
