using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Interfaces;

public interface IUsuarioService
{
    Task<Result<IReadOnlyList<RolDto>>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<UsuarioDto>>> GetAllAsync(int? idRol = null, bool? activo = null, CancellationToken cancellationToken = default);
    Task<Result<UsuarioDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<UsuarioDto>> AddAsync(UsuarioCreateDto dto, CancellationToken cancellationToken = default);
    Task<Result<UsuarioDto>> UpdateAsync(int id, UsuarioUpdateDto dto, int idUsuarioAutenticado, CancellationToken cancellationToken = default);
    Task<Result<UsuarioDto>> CambiarEstadoAsync(int id, bool activo, int idUsuarioAutenticado, CancellationToken cancellationToken = default);
}
