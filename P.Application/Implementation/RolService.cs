using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RolService : IRolService
{
    private readonly IRolRepository _repository;
    private readonly IMapper _mapper;

    public RolService(IRolRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<RolDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<RolDto>>(response);
        return Result<IReadOnlyList<RolDto>>.Success(dto);
    }

    public async Task<Result<RolDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<RolDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<RolDto>(response);
        return Result<RolDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RolDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<RolDto>>(response);
        return Result<IReadOnlyList<RolDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RolDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<RolDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<RolDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<RolDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<RolDto>>> FindByNameAsync(string nombre, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(nombre, cancellationToken);
        var dto = _mapper.Map<List<RolDto>>(response);
        return Result<IReadOnlyList<RolDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public Task<Rol> AddAsync(Rol entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(Rol entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
