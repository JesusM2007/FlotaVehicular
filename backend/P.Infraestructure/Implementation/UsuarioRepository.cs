using Microsoft.EntityFrameworkCore;
using P.Infraestructure.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Data;

namespace P.Infraestructure.Implementation;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        return await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(usuario => usuario.Login == login, cancellationToken);
    }

    public async Task<string?> GetRoleNameAsync(int idRol, CancellationToken cancellationToken = default)
    {
        return await _context.Rol
            .Where(rol => rol.IdRol == idRol)
            .Select(rol => rol.Nombre)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Rol>> GetRolesAsync(CancellationToken cancellationToken = default)
        => await _context.Rol.AsNoTracking().OrderBy(rol => rol.IdRol).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Usuario>> GetAllAsync(int? idRol = null, bool? activo = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Usuario.AsNoTracking().Include(u => u.Rol).AsQueryable();
        if (idRol.HasValue)
            query = query.Where(u => u.IdRol == idRol.Value);
        if (activo.HasValue)
            query = query.Where(u => u.Activo == activo.Value);
        return await query.OrderBy(u => u.IdUsuario).ToListAsync(cancellationToken);
    }

    public async Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Usuario.AsNoTracking().Include(u => u.Rol)
            .SingleOrDefaultAsync(u => u.IdUsuario == id, cancellationToken);

    public async Task<bool> LoginExisteAsync(string login, int? excluirId = null, CancellationToken cancellationToken = default)
        => await _context.Usuario.AnyAsync(u => u.Login == login.Trim()
            && (!excluirId.HasValue || u.IdUsuario != excluirId.Value), cancellationToken);

    public async Task<IReadOnlyDictionary<int, bool>> GetActividadAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
    {
        // EXISTS se resuelve en SQL; no se cargan órdenes, lecturas ni historiales.
        return await _context.Usuario.Where(u => ids.Contains(u.IdUsuario))
            .Select(u => new
            {
                u.IdUsuario,
                TieneActividad = u.OrdenesSolicitadas.Any() || u.LecturasUsoRegistradas.Any()
                    || u.HistorialesEstadoActivo.Any() || u.HistorialesEstadoOrden.Any()
            })
            .ToDictionaryAsync(u => u.IdUsuario, u => u.TieneActividad, cancellationToken);
    }

    public async Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        // ValueGeneratedNever: reserva MAX + 1 hasta confirmar el INSERT.
        // UPDLOCK evita que dos altas concurrentes reserven el mismo identificador.
        var lastId = await _context.Database.SqlQuery<int>(
            $"SELECT COALESCE(MAX([IdUsuario]), 0) AS [Value] FROM [Usuario] WITH (UPDLOCK, HOLDLOCK)")
            .SingleAsync(cancellationToken);
        entity.IdUsuario = checked(lastId + 1);
        _context.Usuario.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default)
        => await _context.Usuario.Where(u => u.IdUsuario == entity.IdUsuario)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.NombreCompleto, entity.NombreCompleto)
                .SetProperty(u => u.Login, entity.Login)
                .SetProperty(u => u.IdRol, entity.IdRol)
                .SetProperty(u => u.PasswordHash, entity.PasswordHash), cancellationToken) > 0;

    public async Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken cancellationToken = default)
        => await _context.Usuario.Where(u => u.IdUsuario == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.Activo, activo), cancellationToken) > 0;

    public async Task ActualizarUltimoAccesoAsync(int id, DateTime fecha, CancellationToken cancellationToken = default)
    {
        await _context.Usuario.Where(u => u.IdUsuario == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.FechaUltimoAcceso, (DateTime?)fecha), cancellationToken);
    }
}
