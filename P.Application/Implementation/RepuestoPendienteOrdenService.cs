using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoPendienteOrdenService : IRepuestoPendienteOrdenService
{
    private readonly IRepuestoPendienteOrdenRepository _repository;
    private readonly IMapper _mapper;

    public RepuestoPendienteOrdenService(IRepuestoPendienteOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Success(dto);
    }

    public async Task<Result<RepuestoPendienteOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<RepuestoPendienteOrdenDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<RepuestoPendienteOrdenDto>(response);
        return Result<RepuestoPendienteOrdenDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByEstadoAsync(estado, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoPendienteOrdenDto>>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRepuestoAsync(idRepuesto, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return Result<IReadOnlyList<RepuestoPendienteOrdenDto>>.Success(dto);
    }

    public Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
