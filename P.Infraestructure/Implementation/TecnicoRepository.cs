using System.Linq.Expressions;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class TecnicoRepository : Repository<Tecnico, int>, ITecnicoRepository
{
    public TecnicoRepository(AppDbContext context) : base(context)
    {
    }

    protected override int GetKey(Tecnico entity) => entity.IdTecnico;

    protected override Expression<Func<Tecnico, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdTecnico == id;
}
