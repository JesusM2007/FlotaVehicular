using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IMapper _mapper;

    public UsuarioService(IUsuarioRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public async Task<Result<UsuarioDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<UsuarioDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<UsuarioDto>(response);
        return Result<UsuarioDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<UsuarioDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<UsuarioDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<UsuarioDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRolAsync(idRol, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> FindByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByLoginAsync(login, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<UsuarioDto>>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetActivosAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return Result<IReadOnlyList<UsuarioDto>>.Success(dto);
    }

    public Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
