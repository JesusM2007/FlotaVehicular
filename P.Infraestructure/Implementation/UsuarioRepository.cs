using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class UsuarioRepository : Repository<Usuario, int>, IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Entry(entity).State = EntityState.Added;
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    protected override int GetKey(Usuario entity) => entity.IdUsuario;

    protected override Expression<Func<Usuario, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdUsuario == id;
}
