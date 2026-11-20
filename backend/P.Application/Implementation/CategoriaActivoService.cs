using MapsterMapper;
using P.Application.Interfaces;
using P.Application.Validation;
using P.Domain.DTO;
using Microsoft.Extensions.Logging;
using P.Domain.DTO.PatternResult;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoriaActivoService> _logger;

    public CategoriaActivoService(ICategoriaActivoRepository repository, IMapper mapper, ILogger<CategoriaActivoService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    // =====================================================================
    // LECTURAS
    // =====================================================================
    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<CategoriaActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<CategoriaActivoDetailDto>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        var dto = await MapDetailAsync(response, cancellationToken);
        return Result<CategoriaActivoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<CategoriaActivoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        var response = await _repository.ExistsByDescriptionAsync(description, cancellationToken);
        return Result<bool>.Success(response);
    }

    // =====================================================================
    // ESCRITURAS (rubros D2, D7, D8)
    // =====================================================================
    public async Task<Result<CategoriaActivoDetailDto>> AddAsync(CategoriaActivoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Nombre = dto.Nombre?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<CategoriaActivoDetailDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        if (await _repository.NombreExisteAsync(dto.Nombre, excluirId: null, cancellationToken))
        {
            _logger.LogWarning("Nombre de categoría duplicado: {Nombre}", dto.Nombre);
            return Result<CategoriaActivoDetailDto>.Failure(409, "Conflict", $"La categoría '{dto.Nombre}' ya existe.", "NOMBRE_DUPLICADO");
        }

        var entity = _mapper.Map<CategoriaActivo>(dto);
        await _repository.AddAsync(entity, cancellationToken);

        var created = await _repository.GetByIdAsync(entity.IdCategoriaActivo, cancellationToken);
        var data = await MapDetailAsync(created!, cancellationToken);
        _logger.LogInformation("Categoría de activo {IdCategoriaActivo} creada: {Nombre}", entity.IdCategoriaActivo, entity.Nombre);
        return Result<CategoriaActivoDetailDto>.Success(data, 201, "Created", "Categoría registrada.");
    }

    public async Task<Result<CategoriaActivoDetailDto>> UpdateAsync(int id, CategoriaActivoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Nombre = dto.Nombre?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<CategoriaActivoDetailDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        if (!await _repository.ExistsAsync(id, cancellationToken))
            return Result<CategoriaActivoDetailDto>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        if (await _repository.NombreExisteAsync(dto.Nombre, id, cancellationToken))
            return Result<CategoriaActivoDetailDto>.Failure(409, "Conflict", $"La categoría '{dto.Nombre}' ya existe.", "NOMBRE_DUPLICADO");

        var entity = _mapper.Map<CategoriaActivo>(dto);
        entity.IdCategoriaActivo = id;
        await _repository.UpdateAsync(entity, cancellationToken);

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<CategoriaActivoDetailDto>.Success(data, 200, "OK", "Categoría actualizada.");
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await _repository.ExistsAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        if (await _repository.HasActivosAsync(id, cancellationToken))
            return Result<int>.Failure(409, "Conflict", "No se puede eliminar: la categoría tiene activos asociados.", "TIENE_ACTIVOS");

        if (!await _repository.DeleteAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        return Result<int>.Success(id, 200, "OK", "Categoría eliminada.");
    }

    private async Task<List<CategoriaActivoListDto>> MapListAsync(IReadOnlyList<CategoriaActivo> entities, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<List<CategoriaActivoListDto>>(entities);
        if (data.Count == 0)
            return data;

        var counts = await _repository.CountActivosByCategoriaAsync(data.Select(c => c.IdCategoriaActivo).ToArray(), cancellationToken);
        foreach (var item in data)
            item.CantidadActivos = counts.GetValueOrDefault(item.IdCategoriaActivo);
        return data;
    }

    private async Task<CategoriaActivoDetailDto> MapDetailAsync(CategoriaActivo entity, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<CategoriaActivoDetailDto>(entity);
        data.CantidadActivos = await _repository.CountActivosAsync(entity.IdCategoriaActivo, cancellationToken);
        return data;
    }
}
