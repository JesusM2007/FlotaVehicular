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
        var response = await ReadQuery
            .OrderByDescending(entity => entity.FechaCreacion)
            .ThenBy(entity => entity.IdUsuario)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Usuario>> FindByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(login);
        login = login.Trim();

        var response = await ReadQuery
            .Where(entity => entity.Login.Contains(login))
            .OrderBy(entity => entity.IdUsuario)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Usuario>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        ArgumentOutOfRangeException.ThrowIfGreaterThan((long)(pageNumber - 1) * pageSize, int.MaxValue);

        var response = await ReadQuery
            .OrderBy(entity => entity.IdUsuario)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Usuario>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.Activo)
            .OrderBy(entity => entity.NombreCompleto)
            .ThenBy(entity => entity.IdUsuario)
            .ToListAsync(cancellationToken);
        return response;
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
        var response = await ReadQuery
            .CountAsync(cancellationToken);
        return response;
    }

    protected override IQueryable<Usuario> ReadQuery => _context.Usuario.AsNoTracking().Include(u => u.Rol);

    protected override int GetKey(Usuario entity) => entity.IdUsuario;

    protected override Expression<Func<Usuario, bool>> CreateKeyPredicate(int id)
        => entity => entity.IdUsuario == id;

    public async Task<IReadOnlyList<Usuario>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        var response = await ReadQuery
            .Where(entity => entity.NombreCompleto.Contains(name))
            .OrderBy(entity => entity.IdUsuario)
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<IReadOnlyList<Usuario>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var response = await ReadQuery
            .Where(entity => entity.IdRol == idRol)
            .OrderBy(entity => entity.IdUsuario)
            .ToListAsync(cancellationToken);
        return response;
    }
}
