using MapsterMapper;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Application.Validation;
using P.Domain.DTO;
using Microsoft.Extensions.Logging;
using P.Domain.DTO.PatternResult;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenMantenimientoService : IOrdenMantenimientoService
{
    /// <summary>Nombre del estado inicial en el catalogo. Se resuelve por nombre, no por id fijo.</summary>
    private const string EstadoInicial = EstadosOrden.Solicitada;

    private readonly IOrdenMantenimientoRepository _repository;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IMapper _mapper;
    private readonly ILogger<OrdenMantenimientoService> _logger;
    private readonly INotificadorStock _notificadorStock;

    public OrdenMantenimientoService(IOrdenMantenimientoRepository repository, ITecnicoRepository tecnicos, IMapper mapper,
        ILogger<OrdenMantenimientoService> logger, INotificadorStock notificadorStock)
    {
        _repository = repository;
        _tecnicos = tecnicos;
        _mapper = mapper;
        _logger = logger;
        _notificadorStock = notificadorStock;
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> BuscarAsync(
        int? idEstadoOrden, int? idActivo, int pageNumber, int pageSize,
        int? idUsuarioSolicitante, CancellationToken cancellationToken = default, bool pendientesGestion = false)
    {
        var errors = DtoValidator.Validate(new PaginationDto
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        }).ToDictionary(error => error.Key, error => error.Value);
        if (idEstadoOrden <= 0)
            errors[nameof(idEstadoOrden)] = ["El identificador debe ser mayor que cero."];
        if (idActivo <= 0)
            errors[nameof(idActivo)] = ["El identificador debe ser mayor que cero."];

        if (errors.Count > 0)
            return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Failure(
                400, "Bad Request", "Los filtros o la paginación no son válidos.", "VALIDACION", errors);

        var (ordenes, total) = await _repository.BuscarAsync(
            idEstadoOrden, idActivo, pageNumber, pageSize, idUsuarioSolicitante, cancellationToken, pendientesGestion);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(ordenes);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Paged(dto, pageNumber, pageSize, total);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetMisSolicitudesAsync(
    int idUsuario, int pageNumber, int pageSize,
    CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        });

        if (errors.Count > 0)
            return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Failure(
                400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var ordenes = await _repository.GetByUsuarioAsync(
            idUsuario, pageNumber, pageSize, cancellationToken);

        var total = await _repository.CountByUsuarioAsync(idUsuario, cancellationToken);

        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(ordenes);

        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Paged(
            dto, pageNumber, pageSize, total);
    }

    public async Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetHistorialAsync(
        int id, int pageNumber, int pageSize, int? idUsuarioSolicitante,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        });
        if (errors.Count > 0)
            return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Failure(
                400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var orden = await _repository.GetByIdAsync(id, cancellationToken);
        if (orden is null)
            return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");
        if (idUsuarioSolicitante.HasValue
            && orden.IdUsuarioSolicitante != idUsuarioSolicitante.Value)
            return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Failure(
                403, "Forbidden", "No tiene permiso para consultar esta orden.", "ACCESO_DENEGADO");

        var historial = await _repository.GetHistorialAsync(
            id, pageNumber, pageSize, cancellationToken);
        var total = await _repository.CountHistorialAsync(id, cancellationToken);
        var dto = historial.Select(item => new HistorialEstadoOrdenDto
        {
            IdHistorialEstadoOrden = item.IdHistorialEstadoOrden,
            IdOrdenMantenimiento = item.IdOrdenMantenimiento,
            CodigoOrden = item.OrdenMantenimiento.Codigo,
            EstadoAnterior = item.EstadoAnterior.Nombre,
            EstadoNuevo = item.EstadoNuevo.Nombre,
            IdUsuario = item.IdUsuario,
            Usuario = item.Usuario.NombreCompleto,
            FechaCambio = item.FechaCambio,
            Observacion = item.Observacion
        }).ToArray();

        return Result<IReadOnlyList<HistorialEstadoOrdenDto>>.Paged(
            dto, pageNumber, pageSize, total);
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> GetByIdAsync(
        int id,
        int? idUsuarioSolicitante,
        CancellationToken cancellationToken = default,
        string? rol = null)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);

        if (response is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404,
                "Not Found",
                "No se encontró el registro solicitado.",
                "NO_ENCONTRADO");

        if (idUsuarioSolicitante.HasValue &&
            response.IdUsuarioSolicitante != idUsuarioSolicitante.Value)
        {
            _logger.LogWarning(
                "El usuario {IdUsuario} intentó consultar la orden {IdOrden} sin permiso",
                idUsuarioSolicitante.Value,
                id);

            return Result<OrdenMantenimientoDetailDto>.Failure(
                403,
                "Forbidden",
                "No tiene permiso para consultar esta orden.",
                "ACCESO_DENEGADO");
        }

        var dto = _mapper.Map<OrdenMantenimientoDetailDto>(response);
        AplicarResumenCostos(dto, response);
        dto.Tecnicos = _mapper.Map<List<OrdenTecnicoDetalleDto>>(response.OrdenTecnicos
            .OrderBy(tecnico => tecnico.Tecnico.NombreCompleto)
            .ThenBy(tecnico => tecnico.IdTecnico));
        var repuestos = CrearResumenRepuestos(response);
        dto.RepuestosConsumidos = repuestos.Consumidos;
        dto.RepuestosPendientes = repuestos.Pendientes;
        var fechaEstadoActual = response.HistorialesEstadoOrden
            .Where(historial => historial.IdEstadoNuevo == response.IdEstadoOrden)
            .OrderByDescending(historial => historial.FechaCambio)
            .ThenByDescending(historial => historial.IdHistorialEstadoOrden)
            .Select(historial => (DateTime?)historial.FechaCambio)
            .FirstOrDefault() ?? response.FechaSolicitud;
        dto.DiasEnEstadoActual = MapsterConfig.DiasTranscurridos(fechaEstadoActual);
        dto.AccionesDisponibles = string.IsNullOrWhiteSpace(rol)
            ? []
            : MaquinaEstadosOrden.ObtenerAccionesDisponibles(response.EstadoOrden.Nombre, rol);

        return Result<OrdenMantenimientoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TecnicoElegibleDto>>> GetTecnicosElegiblesAsync(int id, CancellationToken cancellationToken = default)
    {
        var orden = await _repository.GetByIdAsync(id, cancellationToken);
        if (orden is null)
            return Result<IReadOnlyList<TecnicoElegibleDto>>.Failure(
                404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        if (orden.TipoMantenimiento is null || orden.TipoMantenimiento.IdEspecialidadRequerida <= 0)
        {
            _logger.LogError("La orden {IdOrden} no tiene configurada la especialidad requerida", id);
            return Result<IReadOnlyList<TecnicoElegibleDto>>.Failure(
                500, "Internal Server Error", "El tipo de mantenimiento no tiene configurada la especialidad requerida.", "ESPECIALIDAD_REQUERIDA_INVALIDA");
        }

        var tecnicos = await _repository.GetTecnicosElegiblesAsync(
            id, orden.TipoMantenimiento.IdEspecialidadRequerida, cancellationToken);
        var dto = _mapper.Map<List<TecnicoElegibleDto>>(tecnicos);
        return Result<IReadOnlyList<TecnicoElegibleDto>>.Success(dto);
    }

    public async Task<Result<OrdenTecnicosResumenDto>> GetTecnicosAsignadosAsync(int id, int? idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        // Reutiliza la validación de existencia y propietario del detalle de la orden.
        var orden = await GetByIdAsync(id, idUsuarioSolicitante, cancellationToken);
        if (!orden.IsSuccess)
            return Result<OrdenTecnicosResumenDto>.Failure(orden.Status, orden.Title, orden.Detail, orden.Codigo);

        var asignaciones = await _repository.GetTecnicosAsignadosAsync(id, cancellationToken);
        var tecnicos = _mapper.Map<List<OrdenTecnicoDetalleDto>>(asignaciones);
        return Result<OrdenTecnicosResumenDto>.Success(new OrdenTecnicosResumenDto
        {
            IdOrdenMantenimiento = id,
            Tecnicos = tecnicos,
            CantidadTecnicos = tecnicos.Count,
            TotalHoras = tecnicos.Sum(tecnico => tecnico.HorasTrabajadas),
            TotalManoObra = tecnicos.Sum(tecnico => tecnico.CostoManoObra)
        });
    }

    public async Task<Result<OrdenRepuestosResumenDto>> GetRepuestosAsync(
        int id,
        int? idUsuarioSolicitante,
        CancellationToken cancellationToken = default)
    {
        var orden = await _repository.GetByIdAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenRepuestosResumenDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");
        if (idUsuarioSolicitante.HasValue
            && orden.IdUsuarioSolicitante != idUsuarioSolicitante.Value)
        {
            _logger.LogWarning(
                "El usuario {IdUsuario} intentó consultar repuestos de la orden {IdOrden} sin permiso",
                idUsuarioSolicitante.Value, id);
            return Result<OrdenRepuestosResumenDto>.Failure(
                403, "Forbidden", "No tiene permiso para consultar esta orden.", "ACCESO_DENEGADO");
        }

        return Result<OrdenRepuestosResumenDto>.Success(CrearResumenRepuestos(orden));
    }

    private static OrdenRepuestosResumenDto CrearResumenRepuestos(OrdenMantenimiento orden)
    {
        var consumidos = orden.RepuestosUtilizados?.DetallesRepuestoOrden
            .OrderBy(detalle => detalle.FechaUso)
            .ThenBy(detalle => detalle.IdDetalleRepuestoOrden)
            .Select(detalle => new OrdenRepuestoDetalleDto
            {
                IdRepuesto = detalle.IdRepuesto,
                Codigo = detalle.Repuesto.Codigo,
                Nombre = detalle.Repuesto.Nombre,
                UnidadMedida = detalle.Repuesto.UnidadMedida,
                Cantidad = detalle.Cantidad,
                StockDisponible = detalle.Repuesto.StockActual,
                CostoUnitarioAplicado = detalle.CostoUnitarioAplicado,
                Subtotal = detalle.Cantidad * detalle.CostoUnitarioAplicado,
                Estado = "Consumido"
            })
            .ToArray() ?? [];

        var pendientes = orden.RepuestosPendientesOrden
            .Where(pendiente => pendiente.Estado == "Pendiente")
            .OrderBy(pendiente => pendiente.FechaSolicitud)
            .ThenBy(pendiente => pendiente.IdRepuestoPendienteOrden)
            .Select(pendiente => new OrdenRepuestoDetalleDto
            {
                IdRepuesto = pendiente.IdRepuesto,
                Codigo = pendiente.Repuesto.Codigo,
                Nombre = pendiente.Repuesto.Nombre,
                UnidadMedida = pendiente.Repuesto.UnidadMedida,
                Cantidad = pendiente.CantidadPendiente,
                StockDisponible = pendiente.Repuesto.StockActual,
                CostoUnitarioAplicado = null,
                Subtotal = 0m,
                Estado = "Pendiente"
            })
            .ToArray();

        return new OrdenRepuestosResumenDto
        {
            IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
            Consumidos = consumidos,
            Pendientes = pendientes,
            SubtotalRepuestos = consumidos.Sum(detalle => detalle.Subtotal)
        };
    }

    public async Task<Result<OrdenTecnicoDto>> AsignarTecnicoAsync(int id, OrdenTecnicoCreateDto dto, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(e => e.Key, e => e.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenTecnicoDto>.Failure(
                400, "Bad Request", "Revise los datos de la asignación.", "VALIDACION", errors);

        var orden = await _repository.GetByIdAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenTecnicoDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");
        var tecnico = await _tecnicos.GetByIdAsync(dto.IdTecnico, cancellationToken);
        if (tecnico is null)
            return Result<OrdenTecnicoDto>.Failure(
                404, "Not Found", "No se encontró el técnico.", "NO_ENCONTRADO");

        if (orden.EstadoOrden?.Nombre != "En Ejecución")
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "La orden debe estar En Ejecución para asignar técnicos.", "ESTADO_ORDEN_INVALIDO");
        if (await _repository.TieneTecnicoAsignadoAsync(id, dto.IdTecnico, cancellationToken))
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "El técnico ya está asignado a esta orden.", "TECNICO_DUPLICADO");
        if (!tecnico.Activo || !tecnico.Disponible)
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "El técnico debe estar activo y disponible.", "TECNICO_NO_DISPONIBLE");
        if (orden.TipoMantenimiento is null || orden.TipoMantenimiento.IdEspecialidadRequerida <= 0)
        {
            _logger.LogError("La orden {IdOrden} no tiene configurada la especialidad requerida", id);
            return Result<OrdenTecnicoDto>.Failure(
                500, "Internal Server Error", "El tipo de mantenimiento no tiene configurada la especialidad requerida.", "ESPECIALIDAD_REQUERIDA_INVALIDA");
        }
        if (!await _tecnicos.TieneEspecialidadAsync(dto.IdTecnico, orden.TipoMantenimiento.IdEspecialidadRequerida, cancellationToken))
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "El técnico no tiene la especialidad requerida por la orden.", "ESPECIALIDAD_INCOMPATIBLE");

        var asignacion = await _repository.AsignarTecnicoAsync(new OrdenTecnico
        {
            IdOrdenMantenimiento = id,
            IdTecnico = tecnico.IdTecnico,
            FechaAsignacion = DateTime.UtcNow,
            TarifaHoraAplicada = tecnico.TarifaHora,
            HorasTrabajadas = 0m
        }, cancellationToken);
        _logger.LogInformation("Técnico {IdTecnico} asignado a la orden {IdOrden}", tecnico.IdTecnico, id);
        return Result<OrdenTecnicoDto>.Success(
            _mapper.Map<OrdenTecnicoDto>(asignacion), 201, "Created", "Técnico asignado.");
    }

    public async Task<Result<OrdenTecnicoDto>> RegistrarHorasAsync(int id, int idTecnico, OrdenTecnicoHorasDto dto, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(e => e.Key, e => e.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (idTecnico <= 0)
            errors["IdTecnico"] = ["El técnico debe ser un identificador positivo."];
        if (errors.Count > 0)
            return Result<OrdenTecnicoDto>.Failure(
                400, "Bad Request", "Revise las horas registradas.", "VALIDACION", errors);

        var orden = await _repository.GetByIdAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenTecnicoDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");
        if (orden.EstadoOrden?.Nombre != "En Ejecución")
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "La orden debe estar En Ejecución para registrar horas.", "ESTADO_ORDEN_INVALIDO");
        if (!await _repository.TieneTecnicoAsignadoAsync(id, idTecnico, cancellationToken))
            return Result<OrdenTecnicoDto>.Failure(
                404, "Not Found", "El técnico no está asignado a esta orden.", "TECNICO_NO_ASIGNADO");

        var asignacion = await _repository.RegistrarHorasAsync(id, idTecnico, dto.Horas, cancellationToken);
        if (asignacion is null)
            return Result<OrdenTecnicoDto>.Failure(
                409, "Conflict", "La orden o la asignación cambió durante el registro. Consulte nuevamente.", "CONFLICTO");
        _logger.LogInformation("Registradas {Horas} horas del técnico {IdTecnico} en la orden {IdOrden}", dto.Horas, idTecnico, id);
        return Result<OrdenTecnicoDto>.Success(_mapper.Map<OrdenTecnicoDto>(asignacion), 200, "OK", "Horas registradas.");
    }

    public async Task<Result<OrdenRepuestoResultadoDto>> AgregarRepuestoAsync(
        int id,
        OrdenRepuestoCreateDto dto,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenRepuestoResultadoDto>.Failure(
                400, "Bad Request", "Revise los datos del repuesto solicitado.", "VALIDACION", errors);

        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenRepuestoResultadoDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");
        if (orden.EstadoOrden.Nombre != EstadosOrden.EnEjecucion)
            return Result<OrdenRepuestoResultadoDto>.Failure(
                409, "Conflict", "La orden debe estar En Ejecución para registrar repuestos.", "ESTADO_ORDEN_INVALIDO");

        var repuesto = await _repository.GetRepuestoParaUsoAsync(dto.IdRepuesto, cancellationToken);
        if (repuesto is null)
            return Result<OrdenRepuestoResultadoDto>.Failure(
                404, "Not Found", "No se encontró el repuesto.", "NO_ENCONTRADO");

        var stockAntes = repuesto.StockActual;
        if (stockAntes >= dto.Cantidad)
        {
            var costoUnitario = ObtenerPrecioProveedorRecomendado(repuesto);
            if (costoUnitario is null)
                return Result<OrdenRepuestoResultadoDto>.Failure(
                    409, "Conflict", "El repuesto debe tener al menos un proveedor para determinar su costo de uso.", "PROVEEDOR_REQUERIDO");

            var (detalle, stock) = await _repository.RegistrarRepuestoConsumidoAsync(
                id, repuesto.IdRepuesto, dto.Cantidad, costoUnitario.Value, cancellationToken);
            if (stock.CruzoElMinimo)
                await _notificadorStock.PublicarAsync(stock);
            var consumido = CrearResultadoRepuesto(
                orden, repuesto, dto.Cantidad, stock.Actual,
                "Consumido", costoUnitario, detalle.Subtotal, rol);

            _logger.LogInformation(
                "Repuesto {IdRepuesto} consumido en orden {IdOrden}; cantidad {Cantidad}",
                repuesto.IdRepuesto, id, dto.Cantidad);
            return Result<OrdenRepuestoResultadoDto>.Success(
                consumido, 201, "Created", "Repuesto consumido y stock actualizado.");
        }

        _ = MaquinaEstadosOrden.ObtenerTransicionAutomatica(
            orden.EstadoOrden.Nombre, EstadosOrden.EnEsperaDeRepuesto);
        var idEstadoEspera = await _repository.GetIdEstadoPorNombreAsync(
            EstadosOrden.EnEsperaDeRepuesto, cancellationToken);
        if (idEstadoEspera is null)
            return Result<OrdenRepuestoResultadoDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados de la orden está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var fecha = DateTime.UtcNow;
        var idEstadoAnterior = orden.IdEstadoOrden;
        orden.IdEstadoOrden = idEstadoEspera.Value;
        await _repository.RegistrarRepuestoPendienteAsync(
            orden,
            new RepuestoPendienteOrden
            {
                IdOrdenMantenimiento = id,
                IdRepuesto = repuesto.IdRepuesto,
                CantidadPendiente = dto.Cantidad,
                FechaSolicitud = fecha,
                Estado = "Pendiente"
            },
            CrearHistorialOrden(
                orden, idEstadoAnterior, idEstadoEspera.Value, idUsuario, fecha,
                $"Stock insuficiente para {repuesto.Codigo}: disponible {stockAntes}, requerido {dto.Cantidad}."),
            cancellationToken);

        orden.EstadoOrden = new EstadoOrden
        {
            IdEstadoOrden = idEstadoEspera.Value,
            Nombre = EstadosOrden.EnEsperaDeRepuesto
        };
        var pendiente = CrearResultadoRepuesto(
            orden, repuesto, dto.Cantidad, stockAntes,
            "Pendiente", null, 0m, rol);

        _logger.LogInformation(
            "Repuesto {IdRepuesto} pendiente en orden {IdOrden}; disponible {Disponible}, requerido {Requerido}",
            repuesto.IdRepuesto, id, stockAntes, dto.Cantidad);
        return Result<OrdenRepuestoResultadoDto>.Success(
            pendiente, 201, "Created",
            $"Stock insuficiente. Disponible: {stockAntes}; requerido: {dto.Cantidad}. La orden quedó en espera.");
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> ReanudarAsync(
        int id,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "El identificador debe ser mayor que cero.", "VALIDACION",
                new Dictionary<string, string[]> { ["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."] });

        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");

        if (orden.EstadoOrden.Nombre != EstadosOrden.EnEsperaDeRepuesto)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409, "Conflict", "Solo una orden En Espera de Repuesto puede reanudarse.", "TRANSICION_INVALIDA");

        _ = MaquinaEstadosOrden.ObtenerTransicion(
            orden.EstadoOrden.Nombre, EstadosOrden.EnEjecucion, rol);

        var pendientes = await _repository.GetRepuestosPendientesAsync(id, cancellationToken);
        if (pendientes.Count == 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409, "Conflict", "La orden no tiene repuestos pendientes para reanudar.", "SIN_REPUESTOS_PENDIENTES");

        var costosUnitarios = new Dictionary<int, decimal>();
        foreach (var grupo in pendientes.GroupBy(item => item.IdRepuesto))
        {
            var requerido = grupo.Sum(item => item.CantidadPendiente);
            var repuesto = grupo.First().Repuesto;
            if (repuesto.StockActual < requerido)
                throw new P.Domain.Exceptions.StockInsuficienteException(
                    repuesto.StockActual, requerido);

            var costoUnitario = ObtenerPrecioProveedorRecomendado(repuesto);
            if (costoUnitario is null)
                return Result<OrdenMantenimientoDetailDto>.Failure(
                    409, "Conflict", $"El repuesto {repuesto.Codigo} debe tener un proveedor para determinar su costo.", "PROVEEDOR_REQUERIDO");
            costosUnitarios[repuesto.IdRepuesto] = costoUnitario.Value;
        }

        var idEstadoEjecucion = await _repository.GetIdEstadoPorNombreAsync(
            EstadosOrden.EnEjecucion, cancellationToken);
        if (idEstadoEjecucion is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados de la orden está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var fecha = DateTime.UtcNow;
        var idEstadoAnterior = orden.IdEstadoOrden;
        orden.IdEstadoOrden = idEstadoEjecucion.Value;
        var cambios = await _repository.ReanudarConPendientesAsync(
            orden,
            costosUnitarios,
            CrearHistorialOrden(
                orden, idEstadoAnterior, idEstadoEjecucion.Value, idUsuario, fecha,
                "Todos los repuestos pendientes fueron consumidos."),
            cancellationToken);
        foreach (var cambio in cambios.Where(cambio => cambio.CruzoElMinimo))
            await _notificadorStock.PublicarAsync(cambio);

        _logger.LogInformation(
            "Orden {IdOrden} reanudada por {IdUsuario}; {CantidadPendientes} pendientes consumidos",
            id, idUsuario, pendientes.Count);
        return await ObtenerDetalleActualizadoAsync(id, rol, cancellationToken, "Orden reanudada.");
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> DiagnosticarAsync(
        int id,
        OrdenDiagnosticoDto dto,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "Revise los datos del diagnóstico.", "VALIDACION", errors);

        var result = await EjecutarTransicionAsync(
            id,
            EstadosOrden.Diagnosticada,
            idUsuario,
            rol,
            null,
            orden =>
            {
                orden.Diagnostico = dto.Diagnostico.Trim();
                orden.Prioridad = dto.Prioridad.Trim();
            },
            cancellationToken);

        if (result.IsSuccess)
            _logger.LogInformation("Orden {IdOrden} diagnosticada por {IdUsuario}", id, idUsuario);
        return result;
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> AprobarAsync(
        int id,
        OrdenAprobacionDto dto,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (dto.FechaProgramada.HasValue && dto.FechaProgramada.Value.Date < DateTime.UtcNow.Date)
            errors["FechaProgramada"] = ["La fecha programada no puede ser anterior a hoy."];
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "Revise los datos de la aprobación.", "VALIDACION", errors);

        var result = await EjecutarTransicionAsync(
            id,
            EstadosOrden.Aprobada,
            idUsuario,
            rol,
            null,
            orden => orden.FechaProgramada = dto.FechaProgramada!.Value,
            cancellationToken);

        if (result.IsSuccess)
            _logger.LogInformation("Orden {IdOrden} aprobada por {IdUsuario}", id, idUsuario);
        return result;
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> RechazarAsync(
        int id,
        OrdenRechazoDto dto,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "Revise los datos del rechazo.", "VALIDACION", errors);

        var result = await EjecutarTransicionAsync(
            id,
            EstadosOrden.Rechazada,
            idUsuario,
            rol,
            dto.Observacion,
            _ => { },
            cancellationToken);

        if (result.IsSuccess)
            _logger.LogInformation("Orden {IdOrden} rechazada por {IdUsuario}", id, idUsuario);
        return result;
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> IniciarEjecucionAsync(
        int id,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "El identificador debe ser mayor que cero.", "VALIDACION",
                new Dictionary<string, string[]> { ["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."] });

        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");

        _ = MaquinaEstadosOrden.ObtenerTransicion(
            orden.EstadoOrden.Nombre, EstadosOrden.EnEjecucion, rol);

        if (orden.Activo.EstadoActivo.Nombre is "Fuera de Servicio" or "Dado de Baja")
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409, "Conflict", "No se puede iniciar la orden porque el activo tiene un estado administrativo bloqueado.", "ACTIVO_BLOQUEADO");

        var idEstadoOrden = await _repository.GetIdEstadoPorNombreAsync(EstadosOrden.EnEjecucion, cancellationToken);
        var idEstadoActivo = await _repository.GetIdEstadoActivoPorNombreAsync("En Mantenimiento", cancellationToken);
        if (idEstadoOrden is null || idEstadoActivo is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var fecha = DateTime.UtcNow;
        var idEstadoOrdenAnterior = orden.IdEstadoOrden;
        HistorialEstadoActivo? historialActivo = null;
        if (orden.Activo.EstadoActivo.Nombre == "Operativo")
        {
            var idEstadoActivoAnterior = orden.Activo.IdEstadoActivo;
            orden.Activo.IdEstadoActivo = idEstadoActivo.Value;
            historialActivo = new HistorialEstadoActivo
            {
                IdActivo = orden.IdActivo,
                IdEstadoAnterior = idEstadoActivoAnterior,
                IdEstadoNuevo = idEstadoActivo.Value,
                IdUsuario = idUsuario,
                IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                FechaCambio = fecha,
                Observacion = $"Inicio de la orden {orden.Codigo}."
            };
        }

        orden.IdEstadoOrden = idEstadoOrden.Value;
        await _repository.GuardarTransicionAsync(
            orden,
            CrearHistorialOrden(orden, idEstadoOrdenAnterior, idEstadoOrden.Value, idUsuario, fecha, null),
            historialActivo,
            cancellationToken);

        _logger.LogInformation("Orden {IdOrden} iniciada por {IdUsuario}; activo {IdActivo} en mantenimiento",
            id, idUsuario, orden.IdActivo);
        return await ObtenerDetalleActualizadoAsync(id, rol, cancellationToken, "Ejecución iniciada.");
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> CancelarAsync(
        int id,
        OrdenCancelacionDto dto,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto).ToDictionary(error => error.Key, error => error.Value);
        if (id <= 0)
            errors["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "Revise los datos de la cancelación.", "VALIDACION", errors);

        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");

        var estadoAnterior = orden.EstadoOrden.Nombre;
        _ = MaquinaEstadosOrden.ObtenerTransicion(estadoAnterior, EstadosOrden.Cancelada, rol);

        var idEstadoCancelada = await _repository.GetIdEstadoPorNombreAsync(EstadosOrden.Cancelada, cancellationToken);
        if (idEstadoCancelada is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados de la orden está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var fecha = DateTime.UtcNow;
        var idEstadoOrdenAnterior = orden.IdEstadoOrden;
        HistorialEstadoActivo? historialActivo = null;
        var estabaEnProceso = estadoAnterior is EstadosOrden.EnEjecucion or EstadosOrden.EnEsperaDeRepuesto;
        if (estabaEnProceso
            && orden.Activo.EstadoActivo.Nombre == "En Mantenimiento"
            && !await _repository.TieneOtraOrdenActivaAsync(orden.IdActivo, orden.IdOrdenMantenimiento, cancellationToken))
        {
            var idEstadoOperativo = await _repository.GetIdEstadoActivoPorNombreAsync("Operativo", cancellationToken);
            if (idEstadoOperativo is null)
                return Result<OrdenMantenimientoDetailDto>.Failure(
                    500, "Internal Server Error", "El catálogo de estados del activo está incompleto.", "CATALOGO_ESTADO_INVALIDO");

            var idEstadoActivoAnterior = orden.Activo.IdEstadoActivo;
            orden.Activo.IdEstadoActivo = idEstadoOperativo.Value;
            historialActivo = new HistorialEstadoActivo
            {
                IdActivo = orden.IdActivo,
                IdEstadoAnterior = idEstadoActivoAnterior,
                IdEstadoNuevo = idEstadoOperativo.Value,
                IdUsuario = idUsuario,
                IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                FechaCambio = fecha,
                Observacion = $"Cancelación de la orden {orden.Codigo}."
            };
        }

        orden.IdEstadoOrden = idEstadoCancelada.Value;
        orden.FechaCierre = fecha;
        await _repository.GuardarTransicionAsync(
            orden,
            CrearHistorialOrden(
                orden, idEstadoOrdenAnterior, idEstadoCancelada.Value, idUsuario, fecha, dto.Observacion),
            historialActivo,
            cancellationToken);

        _logger.LogInformation("Orden {IdOrden} cancelada por {IdUsuario}", id, idUsuario);
        return await ObtenerDetalleActualizadoAsync(id, rol, cancellationToken, "Orden cancelada.");
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> CompletarAsync(
        int id,
        int idUsuario,
        string rol,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "El identificador debe ser mayor que cero.", "VALIDACION",
                new Dictionary<string, string[]> { ["IdOrdenMantenimiento"] = ["El identificador debe ser mayor que cero."] });

        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");

        _ = MaquinaEstadosOrden.ObtenerTransicion(
            orden.EstadoOrden.Nombre, EstadosOrden.Completada, rol);

        if (!orden.OrdenTecnicos.Any(tecnico => tecnico.HorasTrabajadas > 0m))
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409, "Conflict", "Debe existir al menos un técnico con horas registradas antes de completar la orden.", "HORAS_REQUERIDAS");
        if (orden.RepuestosPendientesOrden.Any(pendiente => pendiente.Estado == "Pendiente"))
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409, "Conflict", "No se puede completar la orden mientras existan repuestos pendientes.", "REPUESTOS_PENDIENTES");

        if (orden.TipoMantenimiento?.Modalidad == "Preventivo")
        {
            var lectura = await _repository.GetUltimaLecturaKilometrajeAsync(orden.IdActivo, cancellationToken);
            if (lectura is null || lectura < orden.Activo.KilometrajeUltimoPreventivo)
                return Result<OrdenMantenimientoDetailDto>.Failure(400, "Bad Request",
                    "Registre una lectura de kilometraje válida antes de completar el preventivo.", "LECTURA_REQUERIDA");
        }

        var idEstadoCompletada = await _repository.GetIdEstadoPorNombreAsync(
            EstadosOrden.Completada, cancellationToken);
        if (idEstadoCompletada is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados de la orden está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var fecha = DateTime.UtcNow;
        var idEstadoOrdenAnterior = orden.IdEstadoOrden;
        HistorialEstadoActivo? historialActivo = null;
        if (orden.Activo.EstadoActivo.Nombre == "En Mantenimiento"
            && !await _repository.TieneOtraOrdenActivaAsync(
                orden.IdActivo, orden.IdOrdenMantenimiento, cancellationToken))
        {
            var idEstadoOperativo = await _repository.GetIdEstadoActivoPorNombreAsync(
                "Operativo", cancellationToken);
            if (idEstadoOperativo is null)
                return Result<OrdenMantenimientoDetailDto>.Failure(
                    500, "Internal Server Error", "El catálogo de estados del activo está incompleto.", "CATALOGO_ESTADO_INVALIDO");

            var idEstadoActivoAnterior = orden.Activo.IdEstadoActivo;
            orden.Activo.IdEstadoActivo = idEstadoOperativo.Value;
            historialActivo = new HistorialEstadoActivo
            {
                IdActivo = orden.IdActivo,
                IdEstadoAnterior = idEstadoActivoAnterior,
                IdEstadoNuevo = idEstadoOperativo.Value,
                IdUsuario = idUsuario,
                IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                FechaCambio = fecha,
                Observacion = $"Finalización de la orden {orden.Codigo}."
            };
        }

        var costoManoObra = orden.OrdenTecnicos.Sum(
            tecnico => tecnico.HorasTrabajadas * tecnico.TarifaHoraAplicada);
        var costoRepuestos = orden.RepuestosUtilizados?.DetallesRepuestoOrden.Sum(
            detalle => detalle.Cantidad * detalle.CostoUnitarioAplicado) ?? 0m;

        orden.CostoTotal = costoManoObra + costoRepuestos;
        orden.FechaCierre = fecha;
        orden.IdEstadoOrden = idEstadoCompletada.Value;

        await _repository.GuardarTransicionAsync(
            orden,
            CrearHistorialOrden(
                orden, idEstadoOrdenAnterior, idEstadoCompletada.Value, idUsuario, fecha, null),
            historialActivo,
            cancellationToken);

        _logger.LogInformation(
            "Orden {IdOrden} completada por {IdUsuario} con costo total {CostoTotal}",
            id, idUsuario, orden.CostoTotal);
        return await ObtenerDetalleActualizadoAsync(id, rol, cancellationToken, "Orden completada.");
    }

    private static HistorialEstadoOrden CrearHistorialOrden(
        OrdenMantenimiento orden,
        int idEstadoAnterior,
        int idEstadoNuevo,
        int idUsuario,
        DateTime fecha,
        string? observacion)
        => new()
        {
            IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
            IdEstadoAnterior = idEstadoAnterior,
            IdEstadoNuevo = idEstadoNuevo,
            IdUsuario = idUsuario,
            FechaCambio = fecha,
            Observacion = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim()
        };

    private static OrdenRepuestoResultadoDto CrearResultadoRepuesto(
        OrdenMantenimiento orden,
        Repuesto repuesto,
        decimal cantidad,
        decimal stockDisponible,
        string estado,
        decimal? costoUnitario,
        decimal subtotal,
        string rol)
        => new()
        {
            IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
            IdRepuesto = repuesto.IdRepuesto,
            CodigoRepuesto = repuesto.Codigo,
            NombreRepuesto = repuesto.Nombre,
            Cantidad = cantidad,
            StockDisponible = stockDisponible,
            CostoUnitarioAplicado = costoUnitario,
            Subtotal = subtotal,
            Estado = estado,
            NombreEstadoOrden = orden.EstadoOrden.Nombre,
            AccionesDisponibles = MaquinaEstadosOrden.ObtenerAccionesDisponibles(
                orden.EstadoOrden.Nombre, rol)
        };

    private static decimal? ObtenerPrecioProveedorRecomendado(Repuesto repuesto)
    {
        if (repuesto.RepuestoProveedores.Count == 0)
            return null;

        var precioMinimo = repuesto.RepuestoProveedores.Min(item => item.PrecioOfrecido);
        var precioMaximo = repuesto.RepuestoProveedores.Max(item => item.PrecioOfrecido);
        var diasMinimos = repuesto.RepuestoProveedores.Min(item => item.TiempoEntregaDias);
        var diasMaximos = repuesto.RepuestoProveedores.Max(item => item.TiempoEntregaDias);

        return repuesto.RepuestoProveedores
            .Select(item => new
            {
                Proveedor = item,
                Puntaje = decimal.Round(
                    60m * (precioMaximo == precioMinimo
                        ? 0m
                        : (item.PrecioOfrecido - precioMinimo) / (precioMaximo - precioMinimo))
                    + 40m * (diasMaximos == diasMinimos
                        ? 0m
                        : (decimal)(item.TiempoEntregaDias - diasMinimos) / (diasMaximos - diasMinimos)),
                    2,
                    MidpointRounding.AwayFromZero)
            })
            .OrderBy(item => item.Puntaje)
            .ThenBy(item => item.Proveedor.PrecioOfrecido)
            .ThenBy(item => item.Proveedor.TiempoEntregaDias)
            .ThenBy(item => item.Proveedor.IdProveedor)
            .Select(item => (decimal?)item.Proveedor.PrecioOfrecido)
            .First();
    }

    private async Task<Result<OrdenMantenimientoDetailDto>> ObtenerDetalleActualizadoAsync(
        int id,
        string rol,
        CancellationToken cancellationToken,
        string mensaje)
    {
        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        if (updated is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "La orden cambió durante la operación.", "NO_ENCONTRADO");

        var data = _mapper.Map<OrdenMantenimientoDetailDto>(updated);
        AplicarResumenCostos(data, updated);
        data.AccionesDisponibles = MaquinaEstadosOrden.ObtenerAccionesDisponibles(updated.EstadoOrden.Nombre, rol);
        return Result<OrdenMantenimientoDetailDto>.Success(data, 200, "OK", mensaje);
    }

    private static void AplicarResumenCostos(
        OrdenMantenimientoDetailDto dto,
        OrdenMantenimiento orden)
    {
        dto.CantidadTecnicos = orden.OrdenTecnicos.Count;
        dto.TotalHoras = orden.OrdenTecnicos.Sum(tecnico => tecnico.HorasTrabajadas);
        dto.CostoManoObra = orden.OrdenTecnicos.Sum(
            tecnico => tecnico.HorasTrabajadas * tecnico.TarifaHoraAplicada);
        dto.SubtotalRepuestos = orden.RepuestosUtilizados?.DetallesRepuestoOrden.Sum(
            detalle => detalle.Cantidad * detalle.CostoUnitarioAplicado) ?? 0m;
        dto.CostoTotal = orden.EstadoOrden.Nombre == EstadosOrden.Completada
            ? orden.CostoTotal
            : dto.CostoManoObra + dto.SubtotalRepuestos;
    }

    private async Task<Result<OrdenMantenimientoDetailDto>> EjecutarTransicionAsync(
        int id,
        string estadoDestino,
        int idUsuario,
        string rol,
        string? observacion,
        Action<OrdenMantenimiento> aplicarCambios,
        CancellationToken cancellationToken)
    {
        var orden = await _repository.GetForTransitionAsync(id, cancellationToken);
        if (orden is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "No se encontró la orden.", "NO_ENCONTRADO");

        _ = MaquinaEstadosOrden.ObtenerTransicion(orden.EstadoOrden.Nombre, estadoDestino, rol);

        var idEstadoDestino = await _repository.GetIdEstadoPorNombreAsync(estadoDestino, cancellationToken);
        if (idEstadoDestino is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error", "El catálogo de estados de la orden está incompleto.", "CATALOGO_ESTADO_INVALIDO");

        var idEstadoAnterior = orden.IdEstadoOrden;
        aplicarCambios(orden);
        orden.IdEstadoOrden = idEstadoDestino.Value;

        await _repository.GuardarTransicionAsync(
            orden,
            new HistorialEstadoOrden
            {
                IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                IdEstadoAnterior = idEstadoAnterior,
                IdEstadoNuevo = idEstadoDestino.Value,
                IdUsuario = idUsuario,
                FechaCambio = DateTime.UtcNow,
                Observacion = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim()
            },
            cancellationToken: cancellationToken);

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        if (updated is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", "La orden cambió durante la operación.", "NO_ENCONTRADO");

        var data = _mapper.Map<OrdenMantenimientoDetailDto>(updated);
        AplicarResumenCostos(data, updated);
        data.AccionesDisponibles = MaquinaEstadosOrden.ObtenerAccionesDisponibles(updated.EstadoOrden.Nombre, rol);
        return Result<OrdenMantenimientoDetailDto>.Success(data, 200, "OK", "Estado de la orden actualizado.");
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByCodigoAsync(codigo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    // =====================================================================
    // CREAR SOLICITUD  (rubros G2, G9 y G10)
    // =====================================================================
    public async Task<Result<OrdenMantenimientoDetailDto>> GenerarPreventivaAsync(int idActivo,
        OrdenPreventivaCreateDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default)
    {
        if (rol != RolesOrden.Administrador)
            return Result<OrdenMantenimientoDetailDto>.Failure(403, "Forbidden", "Solo el Administrador puede generar preventivos.", "ACCESO_DENEGADO");
        var errors = DtoValidator.Validate(dto).ToDictionary(e => e.Key, e => e.Value);
        if (idActivo <= 0) errors["IdActivo"] = ["El identificador debe ser mayor que cero."];
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(400, "Bad Request", "Revise los datos del preventivo.", "VALIDACION", errors);

        await using var transaction = await _repository.IniciarGeneracionPreventivaAsync(idActivo, cancellationToken);
        var activo = await _repository.GetActivoParaPreventivoAsync(idActivo, cancellationToken);
        if (activo is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(404, "Not Found", "No se encontró el vehículo.", "ACTIVO_NO_EXISTE");
        // Una preventiva no es la excepción de emergencia para un vehículo en mantenimiento.
        if (activo.Eliminado || activo.EstadoActivo.Nombre != "Operativo")
            return Result<OrdenMantenimientoDetailDto>.Failure(409, "Conflict", "El vehículo debe estar Operativo para generar una preventiva.", "ACTIVO_BLOQUEADO");
        var evaluacion = CalculadoraPreventivo.Evaluar(activo);
        if (evaluacion.TieneOrdenPreventivaAbierta)
            return Result<OrdenMantenimientoDetailDto>.Failure(409, "Conflict",
                $"El vehículo ya tiene la preventiva abierta {evaluacion.CodigoOrdenPreventivaAbierta}.", "PREVENTIVA_ABIERTA");
        if (evaluacion.EstadoPreventivo is not ("Próximo" or "Vencido"))
            return Result<OrdenMantenimientoDetailDto>.Failure(400, "Bad Request",
                $"El vehículo no requiere una preventiva: {evaluacion.EstadoPreventivo}.", "PREVENTIVO_NO_REQUERIDO");
        var tipo = await _repository.GetTipoMantenimientoAsync(dto.IdTipoMantenimiento, cancellationToken);
        if (tipo?.Modalidad != "Preventivo")
            return Result<OrdenMantenimientoDetailDto>.Failure(400, "Bad Request", "Seleccione un tipo con modalidad Preventivo.", "TIPO_INVALIDO");

        var result = await CrearSolicitudAsync(new OrdenMantenimientoCreateDto
        {
            IdActivo = idActivo, IdTipoMantenimiento = tipo.IdTipoMantenimiento,
            Motivo = FormattableString.Invariant($"Mantenimiento preventivo: kilometraje actual {evaluacion.LecturaActual:0.##} km; intervalo consumido {evaluacion.PorcentajeConsumido:0.##}%."),
            Prioridad = evaluacion.EstadoPreventivo == "Vencido" ? "Alta" : "Media"
        }, idUsuario, cancellationToken, rol, generadaDesdePreventivo: true);
        if (result.IsSuccess) await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public Task<Result<OrdenMantenimientoDetailDto>> AddAsync(
        OrdenMantenimientoCreateDto solicitud,
        int idUsuarioSolicitante,
        CancellationToken cancellationToken = default,
        string? rol = null)
        => CrearSolicitudAsync(solicitud, idUsuarioSolicitante, cancellationToken, rol, generadaDesdePreventivo: false);

    private async Task<Result<OrdenMantenimientoDetailDto>> CrearSolicitudAsync(
        OrdenMantenimientoCreateDto solicitud,
        int idUsuarioSolicitante,
        CancellationToken cancellationToken,
        string? rol,
        bool generadaDesdePreventivo)
    {
        // 1. Validaciones de formato (DataAnnotations) con detalle por campo -> 400
        var errors = DtoValidator.Validate(solicitud);
        if (errors.Count > 0)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "La solicitud no cumple las validaciones de formato.", "VALIDACION", errors);

        // 2. Reglas de negocio: la orden debe apuntar a un activo real (G9 -> 404)
        var estadoActivo = await _repository.GetEstadoActivoParaSolicitudAsync(solicitud.IdActivo, cancellationToken);
        if (estadoActivo is null or "Dado de Baja")
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", $"El activo {solicitud.IdActivo} no existe o está dado de baja.", "ACTIVO_NO_EXISTE");

        var tipo = await _repository.GetTipoMantenimientoAsync(solicitud.IdTipoMantenimiento, cancellationToken);
        if (tipo is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404, "Not Found", $"El tipo de mantenimiento {solicitud.IdTipoMantenimiento} no existe.", "TIPO_NO_EXISTE");
        if (estadoActivo == "En Mantenimiento" && tipo.Modalidad != "Emergencia")
            return Result<OrdenMantenimientoDetailDto>.Failure(409, "Conflict",
                "Este activo está en mantenimiento; solo se permiten órdenes de emergencia.", "ACTIVO_EN_MANTENIMIENTO");
        if (tipo.Modalidad == "Preventivo" && !generadaDesdePreventivo)
            return Result<OrdenMantenimientoDetailDto>.Failure(409, "Conflict",
                "Use la acción de mantenimiento preventivo para generar esta orden.", "USE_FLUJO_PREVENTIVO");

        if (!await _repository.UsuarioExistsAsync(idUsuarioSolicitante, cancellationToken))
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400, "Bad Request", "El usuario autenticado no existe o está inactivo.", "USUARIO_INACTIVO");

        // 3. El estado lo decide el servidor: siempre "Solicitada" (G10)
        var idEstadoInicial = await _repository.GetIdEstadoPorNombreAsync(EstadoInicial, cancellationToken);
        if (idEstadoInicial is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500, "Internal Server Error",
                $"El catálogo de estados no contiene '{EstadoInicial}'. Revise CatalogSeeder.", "CATALOGO_ESTADO_INVALIDO");

        // 4. DTO de entrada -> entidad. El mapper ignora Id, Codigo y las navegaciones.
        var entity = _mapper.Map<OrdenMantenimiento>(solicitud);

        // 5. Datos que define el servidor, nunca el cliente
        entity.IdEstadoOrden = idEstadoInicial.Value;
        entity.IdUsuarioSolicitante = idUsuarioSolicitante;
        entity.FechaSolicitud = solicitud.FechaSolicitud ?? DateTime.UtcNow;
        entity.CostoTotal = 0m;                      // el costo total es del Avance 2
        entity.Diagnostico = null;                   // la maquina de estados es del Avance 2
        entity.FechaCierre = null;

        // 6. Codigo correlativo ORD-AAAA-NNNN, igual que el patron de los seeders
        var fecha = entity.FechaSolicitud;
        var secuencial = await _repository.GetUltimoSecuencialAsync(cancellationToken) + 1;
        entity.Codigo = $"ORD-{fecha.Year}-{secuencial:0000}";

        // 7. INSERT (el repositorio resuelve el IdOrdenMantenimiento con Max + 1)
        await _repository.AddAsync(entity, cancellationToken);

        // 8. Se vuelve a leer con relaciones para responder el detalle completo
        var created = await _repository.GetByIdAsync(entity.IdOrdenMantenimiento, cancellationToken);
        var data = _mapper.Map<OrdenMantenimientoDetailDto>(created!);
        AplicarResumenCostos(data, created!);
        data.AccionesDisponibles = string.IsNullOrWhiteSpace(rol)
            ? []
            : MaquinaEstadosOrden.ObtenerAccionesDisponibles(created!.EstadoOrden.Nombre, rol);

        _logger.LogInformation("Orden de mantenimiento {IdOrdenMantenimiento} creada: {Codigo}", entity.IdOrdenMantenimiento, entity.Codigo);
        return Result<OrdenMantenimientoDetailDto>.Success(data, 201, "Created", "Solicitud registrada.");
    }
}
