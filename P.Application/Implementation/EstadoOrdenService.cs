using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class EstadoOrdenService : IEstadoOrdenService
{
    private readonly IEstadoOrdenRepository _repository;
    private readonly IMapper _mapper;

    public EstadoOrdenService(IEstadoOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return Result<IReadOnlyList<EstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<EstadoOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<EstadoOrdenDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<EstadoOrdenDto>(response);
        return Result<EstadoOrdenDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return Result<IReadOnlyList<EstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EstadoOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<EstadoOrdenDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<EstadoOrdenDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<EstadoOrdenDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return Result<IReadOnlyList<EstadoOrdenDto>>.Success(dto);
    }

    public Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(EstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
