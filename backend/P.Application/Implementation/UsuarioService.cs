using MapsterMapper;
using Microsoft.Extensions.Logging;
using P.Application.Interfaces;
using P.Application.Validation;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(IUsuarioRepository repository, IMapper mapper, ILogger<UsuarioService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetAllAsync(int? idRol = null, bool? activo = null, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetAllAsync(idRol, activo, cancellationToken);
        var data = _mapper.Map<List<UsuarioDto>>(entities);
        if (data.Count > 0)
        {
            var actividad = await _repository.GetActividadAsync(data.Select(u => u.IdUsuario).ToArray(), cancellationToken);
            foreach (var usuario in data)
                usuario.TieneActividad = actividad.GetValueOrDefault(usuario.IdUsuario);
        }
        return Result<IReadOnlyList<UsuarioDto>>.Success(data);
    }

    public async Task<Result<IReadOnlyList<RolDto>>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _repository.GetRolesAsync(cancellationToken);
        return Result<IReadOnlyList<RolDto>>.Success(roles.Select(rol => new RolDto(rol.IdRol, rol.Nombre)).ToArray());
    }

    public async Task<Result<UsuarioDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el usuario.", "NO_ENCONTRADO");
        return Result<UsuarioDto>.Success(await MapAsync(entity, cancellationToken));
    }

    public async Task<Result<UsuarioDto>> AddAsync(UsuarioCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { NombreCompleto = dto.NombreCompleto?.Trim() ?? "", Login = dto.Login?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<UsuarioDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        if (await _repository.LoginExisteAsync(dto.Login, cancellationToken: cancellationToken))
            return Result<UsuarioDto>.Failure(409, "Conflict", "El login ya está registrado.", "LOGIN_DUPLICADO");
        if (await _repository.GetRoleNameAsync(dto.IdRol, cancellationToken) is null)
            return Result<UsuarioDto>.Failure(400, "Bad Request", "El rol indicado no existe.", "ROL_INVALIDO");

        var entity = new Usuario
        {
            NombreCompleto = dto.NombreCompleto,
            Login = dto.Login,
            IdRol = dto.IdRol,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
        await _repository.AddAsync(entity, cancellationToken);
        var created = await _repository.GetByIdAsync(entity.IdUsuario, cancellationToken);
        var data = await MapAsync(created!, cancellationToken);
        _logger.LogInformation("Usuario {IdUsuario} registrado", entity.IdUsuario);
        return Result<UsuarioDto>.Success(data, 201, "Created", "Usuario registrado.");
    }

    public async Task<Result<UsuarioDto>> UpdateAsync(int id, UsuarioUpdateDto dto, int idUsuarioAutenticado, CancellationToken cancellationToken = default)
    {
        dto = dto with { NombreCompleto = dto.NombreCompleto?.Trim() ?? "", Login = dto.Login?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<UsuarioDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el usuario.", "NO_ENCONTRADO");
        if (await _repository.LoginExisteAsync(dto.Login, id, cancellationToken))
            return Result<UsuarioDto>.Failure(409, "Conflict", "El login ya está registrado.", "LOGIN_DUPLICADO");

        var rol = await _repository.GetRoleNameAsync(dto.IdRol, cancellationToken);
        if (rol is null)
            return Result<UsuarioDto>.Failure(400, "Bad Request", "El rol indicado no existe.", "ROL_INVALIDO");
        if (id == idUsuarioAutenticado && rol != "Administrador")
            return Result<UsuarioDto>.Failure(409, "Conflict", "No puede quitarse su propio rol de Administrador.", "CAMBIO_ROL_PROPIO");

        entity.NombreCompleto = dto.NombreCompleto;
        entity.Login = dto.Login;
        entity.IdRol = dto.IdRol;
        if (!string.IsNullOrEmpty(dto.Password))
            entity.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12);
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el usuario.", "NO_ENCONTRADO");

        _logger.LogInformation("Usuario {IdUsuario} actualizado por {IdAdministrador}", id, idUsuarioAutenticado);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<UsuarioDto>> CambiarEstadoAsync(int id, bool activo, int idUsuarioAutenticado, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el usuario.", "NO_ENCONTRADO");
        if (!activo && id == idUsuarioAutenticado)
            return Result<UsuarioDto>.Failure(409, "Conflict", "No puede desactivar su propia cuenta.", "DESACTIVACION_PROPIA");
        if (!await _repository.CambiarEstadoAsync(id, activo, cancellationToken))
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el usuario.", "NO_ENCONTRADO");

        _logger.LogInformation("Estado del usuario {IdUsuario}: {Activo}, cambiado por {IdAdministrador}", id, activo, idUsuarioAutenticado);
        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task<UsuarioDto> MapAsync(Usuario entity, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<UsuarioDto>(entity);
        var actividad = await _repository.GetActividadAsync(new[] { entity.IdUsuario }, cancellationToken);
        data.TieneActividad = actividad.GetValueOrDefault(entity.IdUsuario);
        return data;
    }
}
