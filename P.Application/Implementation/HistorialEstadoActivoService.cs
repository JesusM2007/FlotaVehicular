using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoActivoService : IHistorialEstadoActivoService
{
    private readonly IHistorialEstadoActivoRepository _repository;
    private readonly IMapper _mapper;

    public HistorialEstadoActivoService(IHistorialEstadoActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<HistorialEstadoActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<HistorialEstadoActivoDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<HistorialEstadoActivoDto>(response);
        return Result<HistorialEstadoActivoDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByObservacionAsync(observacion, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioAsync(idUsuario, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Success(dto);
    }

    public Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
