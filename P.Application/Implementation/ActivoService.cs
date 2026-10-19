using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ActivoService : IActivoService
{
    /// <summary>Nombres del catalogo EstadoActivo. Se resuelven por nombre, no por id fijo.</summary>
    private const string EstadoInicial = "Operativo";
    private const string EstadoBaja = "Dado de Baja";

    private readonly IActivoRepository _repository;
    private readonly IMapper _mapper;

    public ActivoService(IActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<ActivoDetailDto>(response);
        return Result<ActivoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<ActivoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<ActivoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<ActivoListDto>>(response);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    // =====================================================================
    // REGISTRAR / ACTUALIZAR / DAR DE BAJA
    // =====================================================================
    public async Task<Result<ActivoDetailDto>> CrearAsync(ActivoGuardarDto activo, CancellationToken cancellationToken = default)
    {
        var invalido = await ValidarAsync(activo, null, cancellationToken);
        if (invalido is not null)
            return invalido;

        var idEstadoInicial = await _repository.GetIdEstadoPorNombreAsync(EstadoInicial, cancellationToken);
        if (idEstadoInicial is null)
            return Result<ActivoDetailDto>.Failure(
                500, "Internal Server Error",
                $"El catálogo de estados no contiene '{EstadoInicial}'. Revise CatalogSeeder.", "CATALOGO_ESTADO_INVALIDO");

        var entity = _mapper.Map<Activo>(activo);
        entity.Codigo = entity.Codigo.Trim();
        entity.IdEstadoActivo = idEstadoInicial.Value;
        entity.Eliminado = false;
        entity.FechaBaja = null;

        await _repository.AddAsync(entity, cancellationToken);

        var created = await _repository.GetByIdAsync(entity.IdActivo, cancellationToken);
        return Result<ActivoDetailDto>.Success(_mapper.Map<ActivoDetailDto>(created!), 201, "Created", "Activo registrado.");
    }

    public async Task<Result<ActivoDetailDto>> ActualizarAsync(int id, ActivoGuardarDto activo, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var invalido = await ValidarAsync(activo, id, cancellationToken);
        if (invalido is not null)
            return invalido;

        // Activo es un record: Mapster crea una instancia nueva en vez de mutar la existente,
        // asi que se mapea aparte y se conserva lo que el cliente no controla (id, estado, baja).
        var entity = _mapper.Map<Activo>(activo);
        entity.Codigo = entity.Codigo.Trim();
        entity.IdActivo = existing.IdActivo;
        entity.IdEstadoActivo = existing.IdEstadoActivo;
        entity.Eliminado = existing.Eliminado;
        entity.FechaBaja = existing.FechaBaja;

        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        return Result<ActivoDetailDto>.Success(_mapper.Map<ActivoDetailDto>(updated!), 200, "OK", "Activo actualizado.");
    }

    public async Task<Result<bool>> DarDeBajaAsync(int id, CancellationToken cancellationToken = default)
    {
        var idEstadoBaja = await _repository.GetIdEstadoPorNombreAsync(EstadoBaja, cancellationToken);
        if (idEstadoBaja is null)
            return Result<bool>.Failure(
                500, "Internal Server Error",
                $"El catálogo de estados no contiene '{EstadoBaja}'. Revise CatalogSeeder.", "CATALOGO_ESTADO_INVALIDO");

        if (!await _repository.DarDeBajaAsync(id, idEstadoBaja.Value, DateTime.UtcNow, cancellationToken))
            return Result<bool>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        return Result<bool>.Success(true, 200, "OK", "Activo dado de baja.");
    }

    /// <summary>Validaciones comunes de crear y actualizar. Devuelve null si todo es valido.</summary>
    private async Task<Result<ActivoDetailDto>?> ValidarAsync(ActivoGuardarDto activo, int? idActual, CancellationToken cancellationToken)
    {
        var errors = DtoValidator.Validate(activo).ToDictionary(item => item.Key, item => item.Value);
        if (activo.FechaAdquisicion?.Date > DateTime.Today)
            errors["FechaAdquisicion"] = ["La fecha de adquisición no puede ser futura."];
        if (errors.Count > 0)
            return Result<ActivoDetailDto>.Failure(
                400, "Bad Request", "El activo no cumple las validaciones de formato.", "VALIDACION", errors);

        if (!await _repository.CategoriaActivoExistsAsync(activo.IdCategoriaActivo, cancellationToken))
            return Result<ActivoDetailDto>.Failure(
                404, "Not Found", $"La categoría {activo.IdCategoriaActivo} no existe.", "CATEGORIA_NO_EXISTE");

        var codigo = activo.Codigo.Trim();
        if (await _repository.CodigoExistsAsync(codigo, idActual, cancellationToken))
            return Result<ActivoDetailDto>.Failure(
                409, "Conflict", $"Ya existe un activo con el código '{codigo}'.", "CODIGO_DUPLICADO");

        return null;
    }
}
