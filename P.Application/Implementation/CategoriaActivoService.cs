using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;
    private readonly IMapper _mapper;

    public CategoriaActivoService(ICategoriaActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoDto>>.Success(dto);
    }

    public async Task<Result<CategoriaActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<CategoriaActivoDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<CategoriaActivoDto>(response);
        return Result<CategoriaActivoDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<CategoriaActivoDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<CategoriaActivoDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public Task<CategoriaActivo> AddAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(CategoriaActivo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
