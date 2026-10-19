using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoOrdenService : IHistorialEstadoOrdenService
{
    private readonly IHistorialEstadoOrdenRepository _repository;
    private readonly IMapper _mapper;

    public HistorialEstadoOrdenService(IHistorialEstadoOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<HistorialEstadoOrdenDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<HistorialEstadoOrdenDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<HistorialEstadoOrdenDto>(response);
        return Result<HistorialEstadoOrdenDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByObservacionAsync(observacion, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioAsync(idUsuario, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Success(dto);
    }

    public Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
