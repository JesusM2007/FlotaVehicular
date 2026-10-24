using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class TipoMantenimientoService : ITipoMantenimientoService
{
    private readonly ITipoMantenimientoRepository _repository;
    private readonly IMapper _mapper;

    public TipoMantenimientoService(ITipoMantenimientoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<TipoMantenimientoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return Result<IReadOnlyList<TipoMantenimientoDto>>.Success(dto);
    }

    public async Task<Result<TipoMantenimientoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<TipoMantenimientoDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<TipoMantenimientoDto>(response);
        return Result<TipoMantenimientoDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TipoMantenimientoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return Result<IReadOnlyList<TipoMantenimientoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TipoMantenimientoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<TipoMantenimientoDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<TipoMantenimientoDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<TipoMantenimientoDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return Result<IReadOnlyList<TipoMantenimientoDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<IReadOnlyList<TipoMantenimientoDto>>> GetByEspecialidadRequeridaAsync(int idEspecialidadRequerida, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEspecialidadRequeridaAsync(idEspecialidadRequerida, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return Result<IReadOnlyList<TipoMantenimientoDto>>.Success(dto);
    }

    public Task<TipoMantenimiento> AddAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
