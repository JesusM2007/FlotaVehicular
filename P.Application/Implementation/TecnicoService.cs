using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TecnicoService : ITecnicoService
{
    private readonly ITecnicoRepository _repository;
    private readonly IMapper _mapper;

    public TecnicoService(ITecnicoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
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

    public async Task<Result<TecnicoDetailDto>> AddAsync(TecnicoCreateDto tecnico, CancellationToken cancellationToken = default)
    {
        tecnico = tecnico with { Identificacion = tecnico.Identificacion?.Trim() ?? "", NombreCompleto = tecnico.NombreCompleto?.Trim() ?? "",
            Telefono = tecnico.Telefono?.Trim() ?? "", Correo = tecnico.Correo?.Trim() ?? "" };
        var errors = DtoValidator.Validate(tecnico);
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos del técnico.", "VALIDACION", errors);

        if (await _repository.IdentificacionExistsAsync(tecnico.Identificacion, null, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "La identificación ya está registrada.", "IDENTIFICACION_DUPLICADA");

        var entity = _mapper.Map<Tecnico>(tecnico);
        entity.Activo = true;
        await _repository.AddAsync(entity, cancellationToken);
        var created = await _repository.GetByIdAsync(entity.IdTecnico, cancellationToken);
        var data = await MapDetailAsync(created!, cancellationToken);
        return Result<TecnicoDetailDto>.Success(data, 201, "Created", "Técnico registrado.");
    }

    public async Task<Result<TecnicoDetailDto>> UpdateAsync(int id, TecnicoUpdateDto tecnico, CancellationToken cancellationToken = default)
    {
        tecnico = tecnico with { Identificacion = tecnico.Identificacion?.Trim() ?? "", NombreCompleto = tecnico.NombreCompleto?.Trim() ?? "",
            Telefono = tecnico.Telefono?.Trim() ?? "", Correo = tecnico.Correo?.Trim() ?? "" };
        var errors = DtoValidator.Validate(tecnico);
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos del técnico.", "VALIDACION", errors);

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (await _repository.IdentificacionExistsAsync(tecnico.Identificacion, id, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "La identificación ya está registrada.", "IDENTIFICACION_DUPLICADA");

        // Las entidades son records: se mapea una instancia nueva y el repositorio copia solo sus escalares.
        var entity = _mapper.Map<Tecnico>(tecnico);
        entity.IdTecnico = id;
        entity.Activo = existing.Activo;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<TecnicoDetailDto>.Success(data, 200, "OK", "Técnico actualizado.");
    }

    public async Task<Result<IReadOnlyList<TecnicoListDto>>> SearchAsync(TecnicoSearchDto search, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(search);
        if (errors.Count > 0)
            return Result<IReadOnlyList<TecnicoListDto>>.Failure(400, "Bad Request", "Revise los filtros.", "VALIDACION", errors);
        var entities = await _repository.SearchAsync(search.IdEspecialidad, search.Disponible, cancellationToken);
        var data = await MapListAsync(entities, cancellationToken);
        return Result<IReadOnlyList<TecnicoListDto>>.Success(data);
    }

    public async Task<Result<TecnicoDetailDto>> AddEspecialidadAsync(int idTecnico, TecnicoEspecialidadCreateDto especialidad, CancellationToken cancellationToken = default)
    {
        especialidad = especialidad with { NivelCertificacion = especialidad.NivelCertificacion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(especialidad);
        if (errors.Count > 0)
            return Result<TecnicoDetailDto>.Failure(400, "Bad Request", "Revise los datos de la certificación.", "VALIDACION", errors);
        if (!await _repository.ExistsAsync(idTecnico, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");
        if (!await _repository.EspecialidadExistsAsync(especialidad.IdEspecialidad, cancellationToken))
            return Result<TecnicoDetailDto>.Failure(404, "Not Found", "No se encontró la especialidad.", "NO_ENCONTRADO");
        if (await _repository.GetEspecialidadAsync(idTecnico, especialidad.IdEspecialidad, cancellationToken) is not null)
            return Result<TecnicoDetailDto>.Failure(409, "Conflict", "El técnico ya posee esa especialidad.", "ESPECIALIDAD_DUPLICADA");

        var relacion = _mapper.Map<TecnicoEspecialidad>(especialidad);
        relacion.IdTecnico = idTecnico;
        await _repository.AddEspecialidadAsync(relacion, cancellationToken);
        var updated = await _repository.GetByIdAsync(idTecnico, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<TecnicoDetailDto>.Success(data, 200, "OK", "Especialidad asociada.");
    }

    public async Task<Result<int>> RemoveEspecialidadAsync(int idTecnico, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var relacion = await _repository.GetEspecialidadAsync(idTecnico, idEspecialidad, cancellationToken);
        if (relacion is null)
            return Result<int>.Failure(404, "Not Found", "No se encontró la asociación entre el técnico y la especialidad.", "NO_ENCONTRADO");
        await _repository.RemoveEspecialidadAsync(relacion, cancellationToken);
        return Result<int>.Success(idEspecialidad, 200, "OK", "Especialidad desasociada.");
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
