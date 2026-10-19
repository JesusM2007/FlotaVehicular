using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ActivoService : IActivoService
{
    private readonly IActivoRepository _repository;
    private readonly IMapper _mapper;

    public ActivoService(IActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<ActivoDetailDto>(response);
        return Result<ActivoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<ActivoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<ActivoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(Activo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
