using Microsoft.Extensions.Logging;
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
    private readonly IProveedorRepository _proveedores;
    private readonly ILogger<RepuestoService> _logger;
    private readonly INotificadorStock _notificadorStock;

    public RepuestoService(IRepuestoRepository repository, IMapper mapper, IProveedorRepository proveedores,
        ILogger<RepuestoService> logger, INotificadorStock notificadorStock)
    {
        _repository = repository;
        _mapper = mapper;
        _proveedores = proveedores;
        _logger = logger;
        _notificadorStock = notificadorStock;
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

    public async Task<Result<IReadOnlyList<RepuestoListDto>>> GetStockBajoAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetStockBajoAsync(cancellationToken);
        return Result<IReadOnlyList<RepuestoListDto>>.Success(await MapListAsync(response, cancellationToken));
    }

    public async Task<Result<RepuestoDetailDto>> AddAsync(RepuestoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise los datos del repuesto.", "VALIDACION", errors);
        if (await _repository.CodigoExisteAsync(dto.Codigo, null, cancellationToken))
        {
            _logger.LogWarning("Código de repuesto duplicado: {Codigo}", dto.Codigo);
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "Ya existe un repuesto con ese código.", "CODIGO_DUPLICADO");
        }

        var entity = _mapper.Map<Repuesto>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        var created = await _repository.GetByIdAsync(entity.IdRepuesto, cancellationToken)
            ?? throw new InvalidOperationException("No se pudo recuperar el repuesto recién registrado.");
        _logger.LogInformation("Repuesto {IdRepuesto} creado: {Codigo}", entity.IdRepuesto, entity.Codigo);
        return Result<RepuestoDetailDto>.Success(await MapDetailAsync(created, cancellationToken), 201, "Created", "Repuesto registrado.");
    }

    public async Task<Result<RepuestoDetailDto>> UpdateAsync(int id, RepuestoCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise los datos del repuesto.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (await _repository.CodigoExisteAsync(dto.Codigo, id, cancellationToken))
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "Ese código pertenece a otro repuesto.", "CODIGO_DUPLICADO");

        var entity = _mapper.Map<Repuesto>(dto);
        entity.IdRepuesto = id;
        var cambio = await _repository.ActualizarConStockAsync(entity, cancellationToken);
        if (cambio is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (cambio.CruzoElMinimo)
            await _notificadorStock.PublicarAsync(cambio);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<RepuestoDetailDto>> RegistrarEntradaStockAsync(int id, RepuestoEntradaStockDto dto, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors[nameof(id)] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise la cantidad recibida.", "VALIDACION", errors);

        var updated = await _repository.RegistrarEntradaStockAsync(id, dto.Cantidad!.Value, cancellationToken);
        var repuesto = await _repository.GetByIdAsync(id, cancellationToken);
        if (repuesto is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (!updated)
        {
            _logger.LogWarning("Entrada de stock rechazada por límite para repuesto {IdRepuesto}", id);
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "La entrada supera el límite de stock permitido.", "LIMITE_STOCK");
        }

        _logger.LogInformation("Entrada de {Cantidad} registrada para repuesto {IdRepuesto}", dto.Cantidad.Value, id);
        return Result<RepuestoDetailDto>.Success(await MapDetailAsync(repuesto, cancellationToken), 200, "OK", "Entrada de stock registrada.");
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<int>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (await _repository.HasUsoEnOrdenesAsync(id, cancellationToken))
            return Result<int>.Failure(409, "Conflict", "No se puede eliminar: el repuesto tiene usos o pendientes en órdenes.", "TIENE_ORDENES");
        if (!await _repository.DeleteAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        return Result<int>.Success(id, 200, "OK", "Repuesto eliminado.");
    }

    public async Task<Result<RepuestoDetailDto>> AsociarProveedorAsync(int id, RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Descripcion = dto.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise las condiciones del proveedor.", "VALIDACION", errors);
        var repuesto = await _repository.GetByIdAsync(id, cancellationToken);
        if (repuesto is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        if (await _proveedores.GetByIdAsync(dto.IdProveedor, cancellationToken) is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        if (repuesto.RepuestoProveedores.Any(rp => rp.IdProveedor == dto.IdProveedor))
        {
            _logger.LogWarning("Proveedor {IdProveedor} duplicado para repuesto {IdRepuesto}", dto.IdProveedor, id);
            return Result<RepuestoDetailDto>.Failure(409, "Conflict", "El proveedor ya está asociado a este repuesto.", "PROVEEDOR_DUPLICADO");
        }

        await _repository.AsociarProveedorAsync(new RepuestoProveedor
        {
            IdRepuesto = id, IdProveedor = dto.IdProveedor, PrecioOfrecido = dto.PrecioOfrecido!.Value,
            TiempoEntregaDias = dto.TiempoEntregaDias!.Value, Descripcion = dto.Descripcion
        }, cancellationToken);
        var updated = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("No se pudo recuperar el repuesto después de asociar el proveedor.");
        return Result<RepuestoDetailDto>.Success(await MapDetailAsync(updated, cancellationToken), 201, "Created", "Proveedor asociado.");
    }

    public async Task<Result<RepuestoDetailDto>> ActualizarCondicionesAsync(int id, int idProveedor, RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Descripcion = dto.Descripcion?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<RepuestoDetailDto>.Failure(400, "Bad Request", "Revise las condiciones del proveedor.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");

        var updated = await _repository.ActualizarCondicionesAsync(new RepuestoProveedor
        {
            IdRepuesto = id, IdProveedor = idProveedor, PrecioOfrecido = dto.PrecioOfrecido!.Value,
            TiempoEntregaDias = dto.TiempoEntregaDias!.Value, Descripcion = dto.Descripcion
        }, cancellationToken);
        if (!updated)
            return Result<RepuestoDetailDto>.Failure(404, "Not Found", "No se encontró la asociación entre repuesto y proveedor.", "NO_ENCONTRADO");
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<IReadOnlyList<ProveedorComparacionDto>>> CompararProveedoresAsync(int id, CancellationToken cancellationToken = default)
    {
        var repuesto = await _repository.GetByIdAsync(id, cancellationToken);
        if (repuesto is null)
            return Result<IReadOnlyList<ProveedorComparacionDto>>.Failure(404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");
        var opciones = _mapper.Map<List<ProveedorComparacionDto>>(repuesto.RepuestoProveedores);
        if (opciones.Count == 0)
            return Result<IReadOnlyList<ProveedorComparacionDto>>.Success(opciones);

        var precioMin = opciones.Min(p => p.PrecioOfrecido);
        var precioMax = opciones.Max(p => p.PrecioOfrecido);
        var diasMin = opciones.Min(p => p.TiempoEntregaDias);
        var diasMax = opciones.Max(p => p.TiempoEntregaDias);
        foreach (var opcion in opciones)
        {
            // Un criterio idéntico en todas las ofertas no penaliza a ninguna.
            var precio = precioMax == precioMin ? 0m : (opcion.PrecioOfrecido - precioMin) / (precioMax - precioMin);
            var plazo = diasMax == diasMin ? 0m : (decimal)(opcion.TiempoEntregaDias - diasMin) / (diasMax - diasMin);
            opcion.Puntaje = decimal.Round(60m * precio + 40m * plazo, 2, MidpointRounding.AwayFromZero);
        }
        opciones = opciones.OrderBy(p => p.Puntaje).ThenBy(p => p.PrecioOfrecido)
            .ThenBy(p => p.TiempoEntregaDias).ThenBy(p => p.IdProveedor).ToList();
        for (var i = 0; i < opciones.Count; i++) opciones[i].Posicion = i + 1;
        return Result<IReadOnlyList<ProveedorComparacionDto>>.Success(opciones);
    }

    private static RepuestoCreateDto Normalizar(RepuestoCreateDto dto) => dto with
    {
        Codigo = dto.Codigo?.Trim() ?? "", Nombre = dto.Nombre?.Trim() ?? "",
        Descripcion = dto.Descripcion?.Trim() ?? "", UnidadMedida = dto.UnidadMedida?.Trim() ?? ""
    };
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
