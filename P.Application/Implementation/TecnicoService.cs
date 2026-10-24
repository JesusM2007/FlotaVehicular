using Microsoft.Extensions.Logging;
using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class TecnicoService : ITecnicoService
{
    private readonly ITecnicoRepository _repository;
    private readonly IMapper _mapper;
    private readonly IEspecialidadRepository _especialidades;
    private readonly ILogger<TecnicoService> _logger;

    public TecnicoService(ITecnicoRepository repository, IMapper mapper, IEspecialidadRepository especialidades, ILogger<TecnicoService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _especialidades = especialidades;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(dto);
    }

    public async Task<Result<TecnicoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = await MapDetailAsync(response, cancellationToken);
        return Result<TecnicoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<TecnicoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> GetDisponiblesByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetDisponiblesByEspecialidadAsync(idEspecialidad, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(await MapListAsync(response, cancellationToken));
    }

    public async Task<Result<TecnicoDetailDto>> AddAsync(TecnicoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos del técnico.", "VALIDACION", errors);
        if (await _repository.IdentificacionExisteAsync(dto.Identificacion, null, cancellationToken))
        {
            _logger.LogWarning("Identificación de técnico duplicada: {Identificacion}", dto.Identificacion);
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "La identificación ya pertenece a un técnico.", "IDENTIFICACION_DUPLICADA");
        }

        var entity = _mapper.Map<Tecnico>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        var created = await _repository.GetByIdAsync(entity.IdTecnico, cancellationToken)
            ?? throw new InvalidOperationException("No se pudo recuperar el técnico recién registrado.");
        _logger.LogInformation("Técnico {IdTecnico} creado: {Identificacion}", entity.IdTecnico, entity.Identificacion);
        return Result<TecnicoDetailDto>.Success(await MapDetailAsync(created, cancellationToken), 201, "Created", "Técnico registrado.");
    }

    public async Task<Result<TecnicoDetailDto>> UpdateAsync(int id, TecnicoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos del técnico.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (await _repository.IdentificacionExisteAsync(dto.Identificacion, id, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "La identificación ya pertenece a otro técnico.", "IDENTIFICACION_DUPLICADA");

        var entity = _mapper.Map<Tecnico>(dto);
        entity.IdTecnico = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<int>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (await _repository.HasOrdenesAsync(id, cancellationToken))
            return Result<int>.Failure(409, "Conflict", "No se puede eliminar: el técnico tiene órdenes asociadas.", "TIENE_ORDENES");
        if (!await _repository.DeleteAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        return Result<int>.Success(id, 200, "OK", "Técnico eliminado.");
    }

    public async Task<Result<TecnicoDetailDto>> AsociarEspecialidadAsync(int id, TecnicoEspecialidadCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { NivelCertificacion = dto.NivelCertificacion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto).ToDictionary(e => e.Key, e => e.Value);
        if (dto.FechaObtencion?.Date > DateTime.Today)
            errors[nameof(dto.FechaObtencion)] = ["La fecha de obtención no puede ser futura."];
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos de la asociación.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (await _especialidades.GetByIdAsync(dto.IdEspecialidad, cancellationToken) is null)
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        if (await _repository.TieneEspecialidadAsync(id, dto.IdEspecialidad, cancellationToken))
        {
            _logger.LogWarning("Especialidad {IdEspecialidad} duplicada para técnico {IdTecnico}", dto.IdEspecialidad, id);
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "El técnico ya posee esa especialidad.", "ESPECIALIDAD_DUPLICADA");
        }

        await _repository.AsociarEspecialidadAsync(new TecnicoEspecialidad
        {
            IdTecnico = id, IdEspecialidad = dto.IdEspecialidad,
            NivelCertificacion = dto.NivelCertificacion, FechaObtencion = dto.FechaObtencion!.Value.Date
        }, cancellationToken);
        var updated = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("No se pudo recuperar el técnico después de asociar su especialidad.");
        _logger.LogInformation("Especialidad {IdEspecialidad} asociada al técnico {IdTecnico}", dto.IdEspecialidad, id);
        return Result<TecnicoDetailDto>.Success(await MapDetailAsync(updated, cancellationToken), 201, "Created", "Especialidad asociada.");
    }

    public async Task<Result<bool>> DesasociarEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<bool>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (!await _repository.DesasociarEspecialidadAsync(id, idEspecialidad, cancellationToken))
            return Result<bool>.Failure(404, "Not Found", "El técnico no tiene asociada esa especialidad.", "NO_ENCONTRADO");
        return Result<bool>.Success(true, 200, "OK", "Especialidad desasociada.");
    }

    private static TecnicoCreateDto Normalizar(TecnicoCreateDto dto) => dto with
    {
        Identificacion = dto.Identificacion?.Trim() ?? "", NombreCompleto = dto.NombreCompleto?.Trim() ?? "",
        Telefono = dto.Telefono?.Trim() ?? "", Correo = dto.Correo?.Trim() ?? ""
    };
    public async Task<Result<IReadOnlyList<TecnicoListDto>>> SearchAsync(TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(search);
        if (errors.Count > 0)
            return Result<IReadOnlyList<TecnicoListDto>>.Failure(400, "Bad Request", "Revise los filtros.", "VALIDACION", errors);
        var (entities, totalRecords) = await _repository.SearchAsync(search, cancellationToken);
        var data = await MapListAsync(entities.ToList(), cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Paged(data, search.PageNumber, search.PageSize, totalRecords);
    }

    private async Task<List<TecnicoListDto>> MapListAsync(IReadOnlyList<Tecnico> entities, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<List<TecnicoListDto>>(entities);
        if (data.Count == 0) return data;
        var counts = await _repository.CountEspecialidadesByTecnicoAsync(data.Select(tecnico => tecnico.IdTecnico).ToArray(), cancellationToken);
        foreach (var item in data)
            item.CantidadEspecialidades = counts.GetValueOrDefault(item.IdTecnico);
        return data;
    }

    private async Task<TecnicoDetailDto> MapDetailAsync(Tecnico entity, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<TecnicoDetailDto>(entity);
        var counts = await _repository.CountEspecialidadesByTecnicoAsync([entity.IdTecnico], cancellationToken);
        data.CantidadEspecialidades = counts.GetValueOrDefault(entity.IdTecnico);
        return data;
    }
}
