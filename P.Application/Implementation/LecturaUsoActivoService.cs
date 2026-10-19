using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class LecturaUsoActivoService : ILecturaUsoActivoService
{
    private readonly ILecturaUsoActivoRepository _repository;
    private readonly IMapper _mapper;

    public LecturaUsoActivoService(ILecturaUsoActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return Result<IReadOnlyList<LecturaUsoActivoDto>>.Success(dto);
    }

    public async Task<Result<LecturaUsoActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<LecturaUsoActivoDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<LecturaUsoActivoDto>(response);
        return Result<LecturaUsoActivoDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return Result<IReadOnlyList<LecturaUsoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<LecturaUsoActivoDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<LecturaUsoActivoDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return Result<IReadOnlyList<LecturaUsoActivoDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetByUsuarioRegistroAsync(int idUsuarioRegistro, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioRegistroAsync(idUsuarioRegistro, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return Result<IReadOnlyList<LecturaUsoActivoDto>>.Success(dto);
    }

    public Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
