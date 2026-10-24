using Microsoft.Extensions.Logging;
using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class EspecialidadService : IEspecialidadService
{
    private readonly IEspecialidadRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<EspecialidadService> _logger;

    public EspecialidadService(IEspecialidadRepository repository, IMapper mapper, ILogger<EspecialidadService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<EspecialidadListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<EspecialidadListDto>>(response);
        return Result<IReadOnlyList<EspecialidadListDto>>.Success(dto);
    }

    public async Task<Result<EspecialidadDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<EspecialidadDetailDto>(response);
        return Result<EspecialidadDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EspecialidadListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<EspecialidadListDto>>(response);
        return Result<IReadOnlyList<EspecialidadListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EspecialidadListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<EspecialidadListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<EspecialidadListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<EspecialidadListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<EspecialidadListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<EspecialidadListDto>>(response);
        return Result<IReadOnlyList<EspecialidadListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<EspecialidadDetailDto>> AddAsync(EspecialidadCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<EspecialidadDetailDto>.Failure(400, "Bad Request", "Revise los datos de la especialidad.", "VALIDACION", errors);
        if (await _repository.NombreExisteAsync(dto.Nombre, null, cancellationToken))
        {
            _logger.LogWarning("Nombre de especialidad duplicado: {Nombre}", dto.Nombre);
            return Result<EspecialidadDetailDto>.Failure(409, "Conflict", "Ya existe una especialidad con ese nombre.", "NOMBRE_DUPLICADO");
        }

        var entity = _mapper.Map<Especialidad>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        _logger.LogInformation("Especialidad {IdEspecialidad} creada: {Nombre}", entity.IdEspecialidad, entity.Nombre);
        return Result<EspecialidadDetailDto>.Success(_mapper.Map<EspecialidadDetailDto>(entity), 201, "Created", "Especialidad registrada.");
    }

    public async Task<Result<EspecialidadDetailDto>> UpdateAsync(int id, EspecialidadCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<EspecialidadDetailDto>.Failure(400, "Bad Request", "Revise los datos de la especialidad.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        if (await _repository.NombreExisteAsync(dto.Nombre, id, cancellationToken))
            return Result<EspecialidadDetailDto>.Failure(409, "Conflict", "Ya existe otra especialidad con ese nombre.", "NOMBRE_DUPLICADO");

        var entity = _mapper.Map<Especialidad>(dto);
        entity.IdEspecialidad = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<int>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");

        if (await _repository.HasReferencesAsync(id, cancellationToken))
            return Result<int>.Failure(409, "Conflict", "No se puede eliminar: la especialidad tiene técnicos o tipos de mantenimiento asociados.", "TIENE_REFERENCIAS");

        if (!await _repository.DeleteAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");

        _logger.LogInformation("Especialidad {IdEspecialidad} eliminada", id);
        return Result<int>.Success(id, 200, "OK", "Especialidad eliminada.");
    }

    private static EspecialidadCreateDto Normalizar(EspecialidadCreateDto dto) => dto with
    {
        Nombre = dto.Nombre?.Trim() ?? "", Descripcion = dto.Descripcion?.Trim() ?? ""
    };
}
