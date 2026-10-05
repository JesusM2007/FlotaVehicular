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

    public async Task<IReadOnlyList<Usuario>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .OrderByDescending(u => u.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Usuario>> FindByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .Include(u => u.Rol)
            .Where(u => u.Login.Contains(login))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Usuario>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .OrderBy(u => u.IdUsuario)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Usuario>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .Where(u => u.Activo)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync(cancellationToken);
    }

    public async Task<Usuario?> GetByIdWithRolAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .Include(u => u.Rol)
            .Where(u => u.IdUsuario == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Usuario.CountAsync(cancellationToken);
    }

    protected override int GetKey(Usuario entity) => entity.IdUsuario;

    protected override Expression<Func<Usuario, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdUsuario == id;
}
