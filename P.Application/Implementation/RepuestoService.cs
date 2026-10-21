using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoService : IRepuestoService
{
    private readonly IRepuestoRepository _repository;
    private readonly IMapper _mapper;

    public RepuestoService(IRepuestoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Success(dto);
    }

    public async Task<Result<RepuestoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = await MapDetailAsync(response, cancellationToken);
        return Result<RepuestoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<RepuestoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<RepuestoDetailDto>> AddAsync(RepuestoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Codigo = dto.Codigo?.Trim() ?? "", Nombre = dto.Nombre?.Trim() ?? "", Descripcion = dto.Descripcion?.Trim() ?? "", UnidadMedida = dto.UnidadMedida?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise los datos del repuesto.", "VALIDACION", errors);
        if (await _repository.CodigoExistsAsync(dto.Codigo, null, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "El código del repuesto ya existe.", "CODIGO_DUPLICADO");

        var entity = _mapper.Map<Repuesto>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.IdRepuesto, cancellationToken);
        var data = await MapDetailAsync(saved!, cancellationToken);
        return Result<RepuestoDetailDto>.Success(data, 201, "Created", "Registro creado.");
    }

    public async Task<Result<RepuestoDetailDto>> UpdateAsync(int id, RepuestoUpdateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Codigo = dto.Codigo?.Trim() ?? "", Nombre = dto.Nombre?.Trim() ?? "", Descripcion = dto.Descripcion?.Trim() ?? "", UnidadMedida = dto.UnidadMedida?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise los datos del repuesto.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (await _repository.CodigoExistsAsync(dto.Codigo, id, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "El código del repuesto ya existe.", "CODIGO_DUPLICADO");

        var entity = _mapper.Map<Repuesto>(dto);
        entity.IdRepuesto = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        var saved = await _repository.GetByIdAsync(entity.IdRepuesto, cancellationToken);
        var data = await MapDetailAsync(saved!, cancellationToken);
        return Result<RepuestoDetailDto>.Success(data, 200, "OK", "Registro actualizado.");
    }

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> GetStockBajoAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetStockBajoAsync(cancellationToken);
        var data = await MapListAsync(entities, cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Success(data);
    }

    public async Task<Result<RepuestoDetailDto>> AddProveedorAsync(int idRepuesto, RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Descripcion = dto.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise las condiciones del proveedor.", "VALIDACION", errors);
        if (!await _repository.ExistsAsync(idRepuesto, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (!await _repository.ProveedorExistsAsync(dto.IdProveedor, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        if (await _repository.GetProveedorAsync(idRepuesto, dto.IdProveedor, cancellationToken) is not null)
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "El proveedor ya está asociado. Utilice la actualización de condiciones.", "PROVEEDOR_DUPLICADO");

        var relacion = _mapper.Map<RepuestoProveedor>(dto);
        relacion.IdRepuesto = idRepuesto;
        await _repository.AddProveedorAsync(relacion, cancellationToken);
        var updated = await _repository.GetByIdAsync(idRepuesto, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<RepuestoDetailDto>.Success(data, 200, "OK", "Proveedor asociado.");
    }

    public async Task<Result<RepuestoDetailDto>> UpdateProveedorAsync(int idRepuesto, int idProveedor, RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Descripcion = dto.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise las condiciones del proveedor.", "VALIDACION", errors);
        var relacion = await _repository.GetProveedorAsync(idRepuesto, idProveedor, cancellationToken);
        if (relacion is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró la asociación entre el repuesto y el proveedor.", "NO_ENCONTRADO");

        // Como en Product: se modifica la entidad rastreada y se guarda una sola vez.
        relacion.PrecioOfrecido = dto.PrecioOfrecido;
        relacion.TiempoEntregaDias = dto.TiempoEntregaDias;
        relacion.Descripcion = dto.Descripcion ?? "";
        await _repository.SaveChangesAsync(cancellationToken);
        var updated = await _repository.GetByIdAsync(idRepuesto, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<RepuestoDetailDto>.Success(data, 200, "OK", "Condiciones actualizadas.");
    }

    private async Task<List<RepuestoListDto>> MapListAsync(IReadOnlyList<Repuesto> entities, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<List<RepuestoListDto>>(entities);
        if (data.Count == 0) return data;
        var counts = await _repository.CountProveedoresByRepuestoAsync(data.Select(repuesto => repuesto.IdRepuesto).ToArray(), cancellationToken);
        foreach (var item in data)
            item.CantidadProveedores = counts.GetValueOrDefault(item.IdRepuesto);
        return data;
    }

    private async Task<RepuestoDetailDto> MapDetailAsync(Repuesto entity, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<RepuestoDetailDto>(entity);
        var counts = await _repository.CountProveedoresByRepuestoAsync([entity.IdRepuesto], cancellationToken);
        data.CantidadProveedores = counts.GetValueOrDefault(entity.IdRepuesto);
        return data;
    }
}
