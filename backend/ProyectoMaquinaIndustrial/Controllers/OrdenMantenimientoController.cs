using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using P.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Controllers;

[Route("api/OrdenesMantenimiento")]
[ApiController]
[Produces("application/json")]
[ProducesResponseType(typeof(Result<object>), StatusCodes.Status500InternalServerError)]
public class OrdenMantenimientoController : ApiControllerBase<OrdenMantenimientoController>
{
    private readonly IOrdenMantenimientoService _service;

    public OrdenMantenimientoController(IOrdenMantenimientoService service, ILogger<OrdenMantenimientoController> logger) : base(logger)
    {
        _service = service;
    }

    // El esquema del listado se declara de forma explicita: sin ProducesResponseType,
    // el generador de OpenAPI no publica el cuerpo de las respuestas 200 en las listas.

    /// <summary>Lista las órdenes de mantenimiento.</summary>
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes de mantenimiento")]
    [EndpointDescription("Devuelve el activo, el estado de la orden y los días transcurridos desde la solicitud y en el estado actual.")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca órdenes con filtros combinados y paginación.</summary>
    [HttpGet("buscar")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [EndpointSummary("Buscar ordenes con filtros y paginacion")]
    [EndpointDescription("Filtra por estado, activo y fecha de solicitud antes de paginar. fechaDesde y fechaHasta son opcionales e inclusivas. pendientesGestion limita a Solicitada, Aprobada, En Ejecución y En Espera de Repuesto. Incluye días en el estado actual. Solicitante/Consulta solo recibe sus órdenes. Tamaño de página entre 1 y 50.")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> BuscarAsync(
        [FromQuery, Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int? idEstadoOrden = null,
        [FromQuery, Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int? idActivo = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default,
        [FromQuery] bool pendientesGestion = false,
        [FromQuery] DateOnly? fechaDesde = null,
        [FromQuery] DateOnly? fechaHasta = null)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var idUsuario) || idUsuario <= 0)
            return Unauthorized(Result<IReadOnlyList<OrdenMantenimientoListDto>>.Failure(
                401, "Unauthorized", "El token no identifica al usuario.", "AUTENTICACION_REQUERIDA"));

        int? idUsuarioSolicitante = User.IsInRole("Solicitante/Consulta") ? idUsuario : null;
        var response = await _service.BuscarAsync(
            idEstadoOrden, idActivo, pageNumber, pageSize, idUsuarioSolicitante, cancellationToken,
            pendientesGestion, fechaDesde, fechaHasta);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta las órdenes del usuario autenticado.</summary>
    [HttpGet("mis-solicitudes")]
    [Authorize(Roles = "Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Consultar mis solicitudes")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetMisSolicitudesAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var idUsuario = int.Parse(User.FindFirst("sub")!.Value);

        var response = await _service.GetMisSolicitudesAsync(
            idUsuario, pageNumber, pageSize, cancellationToken);

        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta el historial de estados de una orden.</summary>
    [HttpGet("{idOrdenMantenimiento:int}/historial")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<HistorialEstadoOrdenDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar historial de una orden")]
    [EndpointDescription("Devuelve cronológicamente los cambios de estado, usuario y observación. Solicitante/Consulta solo puede consultar sus propias órdenes.")]
    public async Task<ActionResult<Result<IReadOnlyList<HistorialEstadoOrdenDto>>>> GetHistorialAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        int? idUsuarioSolicitante = User.IsInRole("Solicitante/Consulta")
            ? int.Parse(User.FindFirst("sub")!.Value)
            : null;
        var response = await _service.GetHistorialAsync(
            idOrdenMantenimiento, pageNumber, pageSize,
            idUsuarioSolicitante, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta el detalle de una orden.</summary>
    /// <param name="idOrdenMantenimiento" example="25">Identificador de la orden.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <response code="404">La orden no existe.</response>
    [HttpGet("{idOrdenMantenimiento:int}", Name = "GetOrdenMantenimientoById")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar detalle de una orden")]
    [EndpointDescription("Devuelve los datos de la orden y del vehículo, técnicos con tarifa histórica y horas, repuestos consumidos y pendientes, totales y días en el estado actual. Las acciones dependen del estado y rol autenticado. Solicitante/Consulta solo puede consultar sus propias órdenes. Responde 404 si la orden no existe.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> GetByIdAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        int? idUsuarioSolicitante = null;

        if (User.IsInRole("Solicitante/Consulta"))
        {
            idUsuarioSolicitante = int.Parse(User.FindFirst("sub")!.Value);
        }

        var response = await _service.GetByIdAsync(
            idOrdenMantenimiento,
            idUsuarioSolicitante,
            cancellationToken,
            User.FindFirst("role")?.Value);

        return StatusCode(response.Status, response);
    }

    /// <summary>Registra el diagnóstico y la prioridad de una orden solicitada.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/diagnosticar")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Diagnosticar una orden solicitada")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Cambia Solicitada a Diagnosticada, guarda diagnóstico y prioridad y registra el historial en la misma transacción.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> DiagnosticarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenDiagnosticoDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.DiagnosticarAsync(
            idOrdenMantenimiento,
            dto,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Aprueba una orden diagnosticada y programa su ejecución.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/aprobar")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Aprobar una orden diagnosticada")]
    [EndpointDescription("Exclusivo de Administrador. Cambia Diagnosticada a Aprobada, exige una fecha no anterior a hoy y registra el historial en la misma transacción.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> AprobarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenAprobacionDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.AprobarAsync(
            idOrdenMantenimiento,
            dto,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Rechaza definitivamente una orden diagnosticada.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/rechazar")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Rechazar una orden diagnosticada")]
    [EndpointDescription("Exclusivo de Administrador. Cambia Diagnosticada a Rechazada, admite una observación opcional y registra el historial en la misma transacción.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> RechazarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenRechazoDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.RechazarAsync(
            idOrdenMantenimiento,
            dto,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Inicia la ejecución de una orden aprobada.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/iniciar")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Iniciar ejecución de una orden aprobada")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Cambia Aprobada a En Ejecución y el activo Operativo a En Mantenimiento; ambos cambios y sus historiales se guardan en una sola transacción.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> IniciarEjecucionAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.IniciarEjecucionAsync(
            idOrdenMantenimiento,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cancela una orden desde cualquiera de los estados permitidos.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/cancelar")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Cancelar una orden")]
    [EndpointDescription("Administrador o Coordinador/Técnico. Asigna la fecha de cierre y registra el historial. Si estaba en ejecución o espera, devuelve el activo a Operativo solo cuando no existe otra orden activa y nunca sobrescribe un estado administrativo.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> CancelarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenCancelacionDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.CancelarAsync(
            idOrdenMantenimiento,
            dto,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Completa una orden que se encuentra en ejecución.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/completar")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Completar una orden en ejecución")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Registra la fecha de cierre y el costo de mano de obra más los repuestos utilizados. Devuelve el activo a Operativo solo cuando no tiene otra orden activa.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> CompletarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.CompletarAsync(
            idOrdenMantenimiento,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Agrega un repuesto a una orden en ejecución.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/repuestos")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenRepuestoResultadoDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Agregar un repuesto a una orden")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Con stock suficiente registra el costo del proveedor recomendado y descuenta existencias en una transacción. Sin stock suficiente no descuenta nada, crea el pendiente y cambia automáticamente la orden a En Espera de Repuesto con su historial.")]
    public async Task<ActionResult<Result<OrdenRepuestoResultadoDto>>> AgregarRepuestoAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenRepuestoCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.AgregarRepuestoAsync(
            idOrdenMantenimiento,
            dto,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta los repuestos consumidos y pendientes de una orden.</summary>
    [HttpGet("{idOrdenMantenimiento:int}/repuestos")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<OrdenRepuestosResumenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [EndpointSummary("Consultar repuestos de una orden")]
    [EndpointDescription("Separa las líneas consumidas de las pendientes. Devuelve el costo histórico y subtotal de cada consumo, el stock disponible y el subtotal total sin sumar pendientes. Solicitante/Consulta solo puede consultar sus propias órdenes.")]
    public async Task<ActionResult<Result<OrdenRepuestosResumenDto>>> GetRepuestosAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        int? idUsuarioSolicitante = User.IsInRole("Solicitante/Consulta")
            ? int.Parse(User.FindFirst("sub")!.Value)
            : null;
        var response = await _service.GetRepuestosAsync(
            idOrdenMantenimiento, idUsuarioSolicitante, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Reanuda una orden cuando existe stock para todos sus pendientes.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/reanudar")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Reanudar una orden en espera de repuesto")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Verifica conjuntamente todos los pendientes; solo si hay stock para todos, descuenta existencias, registra las líneas consumidas, atiende los pendientes y cambia la orden a En Ejecución dentro de una sola transacción.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> ReanudarAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.ReanudarAsync(
            idOrdenMantenimiento,
            int.Parse(User.FindFirst("sub")!.Value),
            User.FindFirst("role")!.Value,
            cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta los técnicos elegibles para una orden.</summary>
    [HttpGet("{idOrdenMantenimiento:int}/tecnicos-elegibles")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TecnicoElegibleDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Consultar técnicos elegibles para una orden")]
    [EndpointDescription("Devuelve técnicos activos y disponibles con la especialidad requerida, sin asignación a esta orden. Incluye certificación y tarifa por hora. Responde 404 si la orden no existe y 200 con una lista vacía si no hay candidatos.")]
    public async Task<ActionResult<Result<IReadOnlyList<TecnicoElegibleDto>>>> GetTecnicosElegiblesAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetTecnicosElegiblesAsync(idOrdenMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Consulta técnicos asignados, horas y costos de mano de obra.</summary>
    [HttpGet("{idOrdenMantenimiento:int}/tecnicos")]
    [Authorize(Roles = "Administrador,Coordinador/Técnico,Solicitante/Consulta")]
    [ProducesResponseType(typeof(Result<OrdenTecnicosResumenDto>), StatusCodes.Status200OK)]
    [EndpointSummary("Consultar técnicos, horas y costos de una orden")]
    [EndpointDescription("Devuelve las asignaciones con la especialidad requerida por el tipo de mantenimiento, horas, tarifa histórica y costo por técnico; incluye cantidad de técnicos, total de horas y total de mano de obra. Sin asignaciones devuelve lista vacía y totales cero. Solicitante/Consulta solo puede consultar sus propias órdenes; el propietario se obtiene del JWT. Responde 403 para órdenes ajenas y 404 si la orden no existe.")]
    public async Task<ActionResult<Result<OrdenTecnicosResumenDto>>> GetTecnicosAsignadosAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        CancellationToken cancellationToken = default)
    {
        int? idUsuarioSolicitante = User.IsInRole("Solicitante/Consulta") ? int.Parse(User.FindFirst("sub")!.Value) : null;
        var response = await _service.GetTecnicosAsignadosAsync(idOrdenMantenimiento, idUsuarioSolicitante, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Asigna un técnico a una orden En Ejecución.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/tecnicos")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenTecnicoDto>), StatusCodes.Status201Created)]
    [EndpointSummary("Asignar técnico a una orden")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Requiere una orden En Ejecución y un técnico activo, disponible, con la especialidad requerida y sin asignación previa a la orden. El servidor registra la fecha UTC, conserva la tarifa actual e inicializa las horas en cero. Responde 404 si la orden o el técnico no existen y 409 ante conflictos de negocio.")]
    public async Task<ActionResult<Result<OrdenTecnicoDto>>> AsignarTecnicoAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [FromBody] OrdenTecnicoCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.AsignarTecnicoAsync(idOrdenMantenimiento, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Acumula horas de un técnico asignado a una orden En Ejecución.</summary>
    [HttpPost("{idOrdenMantenimiento:int}/tecnicos/{idTecnico:int}/horas")]
    [Authorize(Roles = "Coordinador/Técnico")]
    [ProducesResponseType(typeof(Result<OrdenTecnicoDto>), StatusCodes.Status200OK)]
    [EndpointSummary("Registrar horas trabajadas de un técnico")]
    [EndpointDescription("Exclusivo de Coordinador/Técnico. Suma más de cero y hasta 24 horas por registro, con hasta dos decimales. Requiere asignación previa y una orden En Ejecución. Conserva la tarifa aplicada y devuelve las horas acumuladas. Responde 404 si la orden o la asignación no existen y 409 si el estado no permite registrar horas.")]
    public async Task<ActionResult<Result<OrdenTecnicoDto>>> RegistrarHorasAsync(
        [Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idOrdenMantenimiento,
        [Range(1, int.MaxValue, ErrorMessage = "El técnico debe ser un identificador positivo.")] int idTecnico,
        [FromBody] OrdenTecnicoHorasDto dto,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.RegistrarHorasAsync(idOrdenMantenimiento, idTecnico, dto, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista órdenes ordenadas por código descendente.</summary>
    [HttpGet("SortDesc")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes ordenadas por codigo descendente")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.GetAllOrderDescAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista órdenes de forma paginada.</summary>
    [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes con paginacion")]
    [EndpointDescription("Pagina de 1 a 100 registros. Responde 400 con el detalle por campo si la paginacion no es valida.")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetPaginationAsync([FromRoute] PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetPaginationAsync(pagination.PageNumber, pagination.PageSize, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Cuenta las órdenes de mantenimiento.</summary>
    [HttpGet("Count")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
    [EndpointSummary("Contar ordenes de mantenimiento")]
    public async Task<ActionResult<Result<int>>> CountAsync(CancellationToken cancellationToken = default)
    {
        var response = await _service.CountAsync(cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Busca órdenes por código.</summary>
    /// <param name="codigo" example="OT-2025-00025">Código de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [HttpGet("{codigo}/Codigo")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Buscar ordenes por codigo")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> FindByCodigoAsync(
        [Required(ErrorMessage = "Debe indicar el texto a buscar.")]
        [StringLength(50, ErrorMessage = "El código a buscar no puede superar 50 caracteres.")]
        [RegularExpression(@"^[\p{L}\p{N}\s.\-]*$", ErrorMessage = "El código a buscar solo admite letras, números, espacios, punto y guion.")]
        string codigo, CancellationToken cancellationToken = default)
    {
        var response = await _service.FindByCodigoAsync(codigo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista las órdenes asociadas a un activo.</summary>
    /// <param name="idActivo" example="12">Identificador del activo.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    [HttpGet("by-activo/{idActivo:int}")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes filtradas por activo")]
    [EndpointDescription("Filtro minimo exigido por el enunciado. Cada orden incluye el codigo y el nombre del activo, su estado, su categoria y los dias transcurridos.")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByActivoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByActivoAsync(idActivo, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista órdenes por tipo de mantenimiento.</summary>
    [HttpGet("by-tipo-mantenimiento/{idTipoMantenimiento:int}")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes por tipo de mantenimiento")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByTipoMantenimientoAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        return StatusCode(response.Status, response);
    }

    /// <summary>Lista órdenes por estado.</summary>
    [HttpGet("by-estado-orden/{idEstadoOrden:int}")]
    [Authorize(Policy = AuthorizationPolicies.FleetManagers)]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrdenMantenimientoListDto>>), StatusCodes.Status200OK)]
    [EndpointSummary("Listar ordenes por estado")]
    [EndpointDescription("En el Avance 1 todas las ordenes nacen en Solicitada; este filtro existe para consultar el catalogo de estados usado.")]
    public async Task<ActionResult<Result<IReadOnlyList<OrdenMantenimientoListDto>>>> GetByEstadoOrdenAsync([Range(1, int.MaxValue, ErrorMessage = "El identificador debe ser mayor que cero.")] int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _service.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        return StatusCode(response.Status, response);
    }

    // =====================================================================
    // CREAR SOLICITUD  (rubro G2)
    // El cliente no envia estado: el servicio lo fuerza en "Solicitada" (G10).
    // El DTO de entrada no tiene propiedad de estado, ni siquiera por error.
    // =====================================================================
    /// <summary>Crea una solicitud de mantenimiento.</summary>
    /// <remarks>El servidor fuerza el estado inicial Solicitada y obtiene el usuario solicitante del token.</remarks>
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.OrderRequesters)]
    [ProducesResponseType(typeof(Result<OrdenMantenimientoDetailDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<Dictionary<string, string[]>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result<object>), StatusCodes.Status409Conflict)]
    [EndpointSummary("Crear solicitud de mantenimiento")]
    [EndpointDescription("Registra una solicitud en estado Solicitada con el usuario del token. Las órdenes preventivas se generan mediante su acción especializada. Un activo En Mantenimiento solo admite solicitudes de emergencia (409). Responde 404 si el activo o el tipo de mantenimiento no existen o el activo está dado de baja.")]
    public async Task<ActionResult<Result<OrdenMantenimientoDetailDto>>> AddAsync([FromBody] OrdenMantenimientoCreateDto solicitud, CancellationToken cancellationToken = default)
    {
        var idUsuarioSolicitante = int.Parse(User.FindFirst("sub")!.Value);
        var response = await _service.AddAsync(
            solicitud,
            idUsuarioSolicitante,
            cancellationToken,
            User.FindFirst("role")?.Value);

        if (!response.IsSuccess)
            return StatusCode(response.Status, response);

        // 201 Created + encabezado Location: /api/OrdenesMantenimiento/{id}
        return CreatedAtRoute("GetOrdenMantenimientoById",
            new { idOrdenMantenimiento = response.Data!.IdOrdenMantenimiento },
            response);
    }
}
