using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Interfaces;

/// <summary>
/// Contrato de consultas, solicitudes, asignación de técnicos y registro de horas del modulo G.
/// Incluye consulta de costos de mano de obra, sin cambios de estado.
/// </summary>
public interface IOrdenMantenimientoService
{
    Task<Result<OrdenMantenimientoDetailDto>> GenerarPreventivaAsync(int idActivo,
        OrdenPreventivaCreateDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> BuscarAsync(
        int? idEstadoOrden, int? idActivo, int pageNumber, int pageSize,
        int? idUsuarioSolicitante, CancellationToken cancellationToken = default, bool pendientesGestion = false,
        DateOnly? fechaDesde = null, DateOnly? fechaHasta = null);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetMisSolicitudesAsync(int idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<HistorialEstadoOrdenDto>>> GetHistorialAsync(
        int id, int pageNumber, int pageSize, int? idUsuarioSolicitante,
        CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> GetByIdAsync(
        int id,
        int? idUsuarioSolicitante,
        CancellationToken cancellationToken = default,
        string? rol = null);

    Task<Result<IReadOnlyList<TecnicoElegibleDto>>> GetTecnicosElegiblesAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<OrdenTecnicosResumenDto>> GetTecnicosAsignadosAsync(int id, int? idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<Result<OrdenRepuestosResumenDto>> GetRepuestosAsync(
        int id, int? idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<Result<OrdenTecnicoDto>> AsignarTecnicoAsync(int id, OrdenTecnicoCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<OrdenTecnicoDto>> RegistrarHorasAsync(int id, int idTecnico, OrdenTecnicoHorasDto dto, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> DiagnosticarAsync(
        int id, OrdenDiagnosticoDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> AprobarAsync(
        int id, OrdenAprobacionDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> RechazarAsync(
        int id, OrdenRechazoDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> IniciarEjecucionAsync(
        int id, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> CancelarAsync(
        int id, OrdenCancelacionDto dto, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> CompletarAsync(
        int id, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<OrdenRepuestoResultadoDto>> AgregarRepuestoAsync(
        int id, OrdenRepuestoCreateDto dto, int idUsuario, string rol,
        CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> ReanudarAsync(
        int id, int idUsuario, string rol, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea una solicitud de mantenimiento. El estado lo asigna el servidor siempre
    /// en "Solicitada" y el cliente no puede indicar otro (rubro G10).
    /// </summary>
    /// <param name="idUsuarioSolicitante">Usuario autenticado obtenido del claim sub.</param>
    Task<Result<OrdenMantenimientoDetailDto>> AddAsync(
        OrdenMantenimientoCreateDto solicitud,
        int idUsuarioSolicitante,
        CancellationToken cancellationToken = default,
        string? rol = null);
}
