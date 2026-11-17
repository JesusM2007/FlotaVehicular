using Microsoft.EntityFrameworkCore;
using P.Application.Interfaces.Repositories;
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
}
