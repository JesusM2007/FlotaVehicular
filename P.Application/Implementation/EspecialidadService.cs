using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EspecialidadService : IEspecialidadService
{
    private readonly IEspecialidadRepository _repository;
    private readonly IMapper _mapper;

    public EspecialidadService(IEspecialidadRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<EspecialidadDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<EspecialidadDto>>(response);
        return Result<IReadOnlyList<EspecialidadDto>>.Success(dto);
    }

    public async Task<Result<EspecialidadDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<EspecialidadDetailDto>(response);
        return Result<EspecialidadDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EspecialidadDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<EspecialidadDto>>(response);
        return Result<IReadOnlyList<EspecialidadDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EspecialidadDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<EspecialidadDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<EspecialidadDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<EspecialidadDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<EspecialidadDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<EspecialidadDto>>(response);
        return Result<IReadOnlyList<EspecialidadDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<EspecialidadDetailDto>> AddAsync(EspecialidadCreateDto especialidad, CancellationToken cancellationToken = default)
    {
        especialidad = especialidad with { Nombre = especialidad.Nombre?.Trim() ?? "", Descripcion = especialidad.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(especialidad);
        if (errors.Count > 0)
            return Result<EspecialidadDetailDto>.Failure(400, "Bad Request", "Revise los datos de la especialidad.", "VALIDACION", errors);
        if (await _repository.NombreExistsAsync(especialidad.Nombre, null, cancellationToken))
            return Result<EspecialidadDetailDto>.Failure(409, "Conflict", "El nombre de especialidad ya existe.", "NOMBRE_DUPLICADO");

        var entity = _mapper.Map<Especialidad>(especialidad);
        await _repository.AddAsync(entity, cancellationToken);
        var created = await _repository.GetByIdAsync(entity.IdEspecialidad, cancellationToken);
        var data = _mapper.Map<EspecialidadDetailDto>(created!);
        return Result<EspecialidadDetailDto>.Success(data, 201, "Created", "Especialidad registrada.");
    }

    public async Task<Result<EspecialidadDetailDto>> UpdateAsync(int id, EspecialidadUpdateDto especialidad, CancellationToken cancellationToken = default)
    {
        especialidad = especialidad with { Nombre = especialidad.Nombre?.Trim() ?? "", Descripcion = especialidad.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(especialidad);
        if (errors.Count > 0)
            return Result<EspecialidadDetailDto>.Failure(400, "Bad Request", "Revise los datos de la especialidad.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        if (await _repository.NombreExistsAsync(especialidad.Nombre, id, cancellationToken))
            return Result<EspecialidadDetailDto>.Failure(409, "Conflict", "El nombre de especialidad ya existe.", "NOMBRE_DUPLICADO");

        var entity = _mapper.Map<Especialidad>(especialidad);
        entity.IdEspecialidad = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<EspecialidadDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        var data = _mapper.Map<EspecialidadDetailDto>(updated!);
        return Result<EspecialidadDetailDto>.Success(data, 200, "OK", "Especialidad actualizada.");
    }
}
