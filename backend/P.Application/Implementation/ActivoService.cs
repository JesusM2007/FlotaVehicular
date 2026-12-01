using Microsoft.Extensions.Logging;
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
    public const long MaxImageSize = 2 * 1024 * 1024;
    public const string ActivoImagesUrl = "/imagenes/activos/";
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    private readonly IActivoRepository _repository;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<ActivoService> _logger;

    public async Task<Result<IReadOnlyList<EvaluacionPreventivaDto>>> EvaluarPreventivoAsync(
        bool soloAlertas = false, CancellationToken cancellationToken = default)
    {
        var activos = await _repository.GetParaEvaluacionPreventivaAsync(cancellationToken);
        var evaluaciones = activos.Select(CalculadoraPreventivo.Evaluar)
            .Where(e => !soloAlertas || e.EstadoPreventivo is "Próximo" or "Vencido")
            .OrderByDescending(e => e.PorcentajeConsumido).ThenBy(e => e.IdActivo).ToArray();
        _logger.LogInformation("Evaluación preventiva: {Cantidad} vehículos; solo alertas: {SoloAlertas}",
            evaluaciones.Length, soloAlertas);
        return Result<IReadOnlyList<EvaluacionPreventivaDto>>.Success(evaluaciones);
    }

    public ActivoService(IActivoRepository repository, IMapper mapper, IFileStorageService fileStorage, ILogger<ActivoService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<LecturaKilometrajeDto>> RegistrarLecturaAsync(
        int id, LecturaKilometrajeCreateDto dto, int idUsuario, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<LecturaKilometrajeDto>.Failure(
                400, "Bad Request", "Revise los datos de la lectura.", "VALIDACION", errors);

        var fecha = dto.FechaLectura ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-6));
        var lectura = await _repository.RegistrarLecturaAsync(new LecturaUsoActivo
        {
            IdActivo = id,
            IdUsuarioRegistro = idUsuario,
            FechaLectura = fecha.ToDateTime(TimeOnly.MinValue),
            KilometrajeAcumulado = dto.KilometrajeAcumulado!.Value
        }, cancellationToken);

        return Result<LecturaKilometrajeDto>.Success(MapLectura(lectura), 201, "Created");
    }

    public async Task<Result<IReadOnlyList<LecturaKilometrajeDto>>> GetLecturasAsync(
        int id, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<LecturaKilometrajeDto>>.Failure(
                400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<IReadOnlyList<LecturaKilometrajeDto>>.Failure(
                404, "Not Found", "No se encontró el activo.", "NO_ENCONTRADO");

        var (lecturas, total) = await _repository.GetLecturasAsync(id, pageNumber, pageSize, cancellationToken);
        return Result<IReadOnlyList<LecturaKilometrajeDto>>.Paged(
            lecturas.Select(MapLectura).ToArray(), pageNumber, pageSize, total);
    }

    private static LecturaKilometrajeDto MapLectura(LecturaUsoActivo lectura)
        => new(lectura.IdLecturaUsoActivo, lectura.IdActivo, lectura.KilometrajeAcumulado,
            DateOnly.FromDateTime(lectura.FechaLectura), lectura.IdUsuarioRegistro);

    public async Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetByIdAsync(id, idUsuarioSolicitante, cancellationToken);
        if (response is null)
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = await MapDetailAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<ActivoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetHistorialAsync(
        int id, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var errors = DtoValidator.Validate(new PaginationDto
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        });
        if (errors.Count > 0)
            return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Failure(
                400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var activo = await _repository.GetByIdAsync(id, null, cancellationToken);
        if (activo is null)
            return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Failure(
                404, "Not Found", "No se encontró el activo.", "NO_ENCONTRADO");

        var historial = await _repository.GetHistorialAsync(
            id, pageNumber, pageSize, idUsuarioSolicitante, cancellationToken);
        var total = await _repository.CountHistorialAsync(
            id, idUsuarioSolicitante, cancellationToken);
        var dto = historial.Select(item => new HistorialEstadoActivoDto
        {
            IdHistorialEstadoActivo = item.IdHistorialEstadoActivo,
            IdActivo = item.IdActivo,
            CodigoActivo = item.Activo.Codigo,
            NombreActivo = item.Activo.Nombre,
            EstadoAnterior = item.EstadoAnterior.Nombre,
            EstadoNuevo = item.EstadoNuevo.Nombre,
            IdUsuario = item.IdUsuario,
            Usuario = item.Usuario.NombreCompleto,
            IdOrdenMantenimiento = item.IdOrdenMantenimiento,
            CodigoOrden = item.OrdenMantenimiento?.Codigo,
            FechaCambio = item.FechaCambio,
            Observacion = item.Observacion
        }).ToArray();

        return Result<IReadOnlyList<HistorialEstadoActivoDto>>.Paged(
            dto, pageNumber, pageSize, total);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null,
        int? idCategoriaActivo = null, int? idEstadoActivo = null)
    {
        var errores = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize })
            .ToDictionary(error => error.Key, error => error.Value);
        if (idCategoriaActivo <= 0)
            errores[nameof(idCategoriaActivo)] = ["La categoría debe tener un identificador mayor que cero."];
        if (idEstadoActivo <= 0)
            errores[nameof(idEstadoActivo)] = ["El estado debe tener un identificador mayor que cero."];
        if (errores.Count > 0)
            return Result<IReadOnlyList<ActivoListDto>>.Failure(400, "Bad Request", "Los filtros o la paginación no son válidos.", "VALIDACION", errores);

        var (activos, total) = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken,
            idCategoriaActivo, idEstadoActivo);
        var dto = await MapListAsync(activos, cancellationToken, idUsuarioSolicitante);
        _logger.LogInformation("Vehículos paginados: {Cantidad} de {Total} en página {Pagina}; categoría {Categoria}, estado {Estado}",
            dto.Count, total, pageNumber, idCategoriaActivo, idEstadoActivo);
        return Result<IReadOnlyList<ActivoListDto>>.Paged(dto, pageNumber, pageSize, total);
    }

    public async Task<Result<IReadOnlyList<CategoriaFiltroActivoDto>>> GetCategoriasDisponiblesAsync(CancellationToken cancellationToken = default)
    {
        var categorias = await _repository.GetCategoriasDisponiblesAsync(cancellationToken);
        _logger.LogInformation("Categorías disponibles para el filtro de vehículos: {Cantidad}", categorias.Count);
        return Result<IReadOnlyList<CategoriaFiltroActivoDto>>.Success(categorias);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => Result<bool>.Success(await _repository.ExistsByDescriptionAsync(description, cancellationToken));

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetByCategoriaActivoAsync(idCategoriaActivo, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetByEstadoActivoAsync(idEstadoActivo, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = await MapListAsync(response, cancellationToken, idUsuarioSolicitante);
        return Result<IReadOnlyList<ActivoListDto>>.Success(dto);
    }

    // =====================================================================
    // REGISTRAR / ACTUALIZAR / DAR DE BAJA
    // =====================================================================
    public async Task<Result<ActivoDetailDto>> CrearAsync(ActivoCreateDto activo, CancellationToken cancellationToken = default)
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
        entity.FechaRegistro = DateTime.UtcNow;
        entity.ImagenUrl = string.Empty;

        await _repository.AddAsync(entity, cancellationToken);

        var created = await _repository.GetByIdAsync(entity.IdActivo, cancellationToken);
        _logger.LogInformation("Activo {IdActivo} creado: {Codigo}", entity.IdActivo, entity.Codigo);
        return Result<ActivoDetailDto>.Success(await MapDetailAsync(created!, cancellationToken), 201, "Created", "Activo registrado.");
    }

    public async Task<Result<ActivoDetailDto>> ActualizarAsync(int id, ActivoCreateDto activo, CancellationToken cancellationToken = default)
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
        entity.FechaRegistro = existing.FechaRegistro;
        entity.ImagenUrl = existing.ImagenUrl;

        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        return Result<ActivoDetailDto>.Success(await MapDetailAsync(updated!, cancellationToken), 200, "OK", "Activo actualizado.");
    }

    public async Task<Result<bool>> DarDeBajaAsync(int id, int idUsuario, CancellationToken cancellationToken = default)
    {
        var idEstadoBaja = await _repository.GetIdEstadoPorNombreAsync(EstadoBaja, cancellationToken);
        if (idEstadoBaja is null)
            return Result<bool>.Failure(
                500, "Internal Server Error",
                $"El catálogo de estados no contiene '{EstadoBaja}'. Revise CatalogSeeder.", "CATALOGO_ESTADO_INVALIDO");

        var cambio = await _repository.GuardarEstadoAdministrativoAsync(
            id, idEstadoBaja.Value, idUsuario, true, "Baja lógica del vehículo.", cancellationToken);
        if (cambio == ResultadoCambioEstadoActivo.NoEncontrado)
            return Result<bool>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");
        if (cambio == ResultadoCambioEstadoActivo.TieneOrdenes)
            return Result<bool>.Failure(409, "Conflict", "No se puede dar de baja: el activo tiene órdenes asociadas.", "TIENE_ORDENES");

        return Result<bool>.Success(true, 200, "OK", "Activo dado de baja.");
    }

    public async Task<Result<ActivoDetailDto>> CambiarEstadoAsync(
        int id, ActivoEstadoUpdateDto estado, int idUsuario, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(estado);
        if (errors.Count > 0)
            return Result<ActivoDetailDto>.Failure(400, "Bad Request", "El estado administrativo no es válido.", "VALIDACION", errors);

        var idEstado = await _repository.GetIdEstadoPorNombreAsync(estado.Estado, cancellationToken);
        if (idEstado is null)
            return Result<ActivoDetailDto>.Failure(500, "Internal Server Error", "No se encontró el estado en el catálogo.", "CATALOGO_ESTADO_INVALIDO");

        var cambio = await _repository.GuardarEstadoAdministrativoAsync(
            id, idEstado.Value, idUsuario, false, estado.Observacion?.Trim(), cancellationToken);
        if (cambio == ResultadoCambioEstadoActivo.NoEncontrado)
            return Result<ActivoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");
        if (cambio == ResultadoCambioEstadoActivo.TieneOrdenes)
            return Result<ActivoDetailDto>.Failure(409, "Conflict", "No se puede cambiar el estado: el activo tiene órdenes abiertas.", "TIENE_ORDENES_ABIERTAS");

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        var data = await MapDetailAsync(updated!, cancellationToken);
        return Result<ActivoDetailDto>.Success(data, 200, "OK", "Estado administrativo actualizado.");
    }

    public async Task<Result<string>> UploadImageAsync(int id, Stream content, string fileName, long length, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetForUpdateAsync(id, cancellationToken);
        if (entity is null)
            return Result<string>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        if (length <= 0 || length > MaxImageSize)
            return Result<string>.Failure(400, "Bad Request", "La imagen debe contener datos y no superar 2 MB.", "IMAGEN_INVALIDA");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(extension))
            return Result<string>.Failure(400, "Bad Request", "La imagen debe ser .jpg, .jpeg, .png o .webp.", "IMAGEN_INVALIDA");

        var newFileName = $"{Guid.NewGuid()}{extension}";
        var oldUrl = entity.ImagenUrl;
        await _fileStorage.SaveAsync(content, newFileName, cancellationToken);
        entity.ImagenUrl = ActivoImagesUrl + newFileName;
        try
        {
            await _repository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            entity.ImagenUrl = oldUrl;
            _fileStorage.Delete(newFileName);
            throw;
        }

        // Solo borra archivos propios generados por este endpoint, no URLs externas ni imágenes del seeder.
        if (!string.IsNullOrEmpty(oldUrl) && oldUrl.StartsWith(ActivoImagesUrl, StringComparison.Ordinal))
        {
            var oldFileName = oldUrl[ActivoImagesUrl.Length..];
            if (oldFileName == Path.GetFileName(oldFileName)
                && Guid.TryParse(Path.GetFileNameWithoutExtension(oldFileName), out _)
                && AllowedImageExtensions.Contains(Path.GetExtension(oldFileName)))
                _fileStorage.Delete(oldFileName);
        }

        return Result<string>.Success(entity.ImagenUrl, 200, "OK", "Imagen actualizada.");
    }

    private async Task<List<ActivoListDto>> MapListAsync(IReadOnlyList<Activo> entities, CancellationToken cancellationToken, int? idUsuarioSolicitante)
    {
        var data = _mapper.Map<List<ActivoListDto>>(entities);
        if (data.Count == 0)
            return data;

        var counts = await _repository.CountOrdenesByActivoAsync(data.Select(activo => activo.IdActivo).ToArray(), cancellationToken, idUsuarioSolicitante);
        var evaluaciones = entities.ToDictionary(a => a.IdActivo, CalculadoraPreventivo.Evaluar);
        foreach (var item in data)
        {
            item.CantidadOrdenes = counts.GetValueOrDefault(item.IdActivo);
            var evaluacion = evaluaciones[item.IdActivo];
            item.LecturaActual = evaluacion.LecturaActual;
            item.KilometrajeAcumulado = evaluacion.KilometrajeAcumulado;
            item.IntervaloMantenimientoKilometros = evaluacion.IntervaloMantenimientoKilometros;
            item.PorcentajeConsumido = evaluacion.PorcentajeConsumido;
            item.EstadoPreventivo = evaluacion.EstadoPreventivo;
        }
        return data;
    }

    private async Task<ActivoDetailDto> MapDetailAsync(Activo entity, CancellationToken cancellationToken, int? idUsuarioSolicitante = null)
    {
        var data = _mapper.Map<ActivoDetailDto>(entity);
        var counts = await _repository.CountOrdenesByActivoAsync([entity.IdActivo], cancellationToken, idUsuarioSolicitante);
        data.CantidadOrdenes = counts.GetValueOrDefault(entity.IdActivo);
        var evaluacion = CalculadoraPreventivo.Evaluar(entity);
        data.LecturaActual = evaluacion.LecturaActual;
        data.KilometrajeAcumulado = evaluacion.KilometrajeAcumulado;
        data.IntervaloMantenimientoKilometros = evaluacion.IntervaloMantenimientoKilometros;
        data.PorcentajeConsumido = evaluacion.PorcentajeConsumido;
        data.EstadoPreventivo = evaluacion.EstadoPreventivo;
        return data;
    }

    /// <summary>Validaciones comunes de crear y actualizar. Devuelve null si todo es valido.</summary>
    private async Task<Result<ActivoDetailDto>?> ValidarAsync(ActivoCreateDto activo, int? idActual, CancellationToken cancellationToken)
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
        {
            _logger.LogWarning("Código de activo duplicado: {Codigo}", codigo);
            return Result<ActivoDetailDto>.Failure(
                409, "Conflict", $"Ya existe un activo con el código '{codigo}'.", "CODIGO_DUPLICADO");
        }

        return null;
    }
}
