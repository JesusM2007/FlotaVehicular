using P.Domain.Entities;
using P.Domain.DTO;

namespace P.Infraestructure.Interfaces;

/// <summary>
/// Contrato de acceso a datos del modulo G.
///
/// No hereda de IRepository&lt;TEntity, TKey&gt;: declara unicamente lo que el modulo
/// necesita. El alcance del Avance 1 no incluye actualizar ni eliminar ordenes, asi
/// que esos metodos no existen aqui (no hay borrado fisico que pueda usarse por error).
/// </summary>
public interface IOrdenMantenimientoRepository
{
    Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> IniciarGeneracionPreventivaAsync(
        int idActivo, CancellationToken cancellationToken = default);
    Task<Activo?> GetActivoParaPreventivoAsync(int idActivo, CancellationToken cancellationToken = default);
    Task<TipoMantenimiento?> GetTipoMantenimientoAsync(int idTipo, CancellationToken cancellationToken = default);
    Task<decimal?> GetUltimaLecturaKilometrajeAsync(int idActivo, CancellationToken cancellationToken = default);

    // ----- Lectura -----
    Task<IReadOnlyList<OrdenMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<OrdenMantenimiento> Ordenes, int Total)> BuscarAsync(
        int? idEstadoOrden, int? idActivo, int pageNumber, int pageSize,
        int? idUsuarioSolicitante, CancellationToken cancellationToken = default, bool pendientesGestion = false,
        DateTime? desde = null, DateTime? hastaExclusiva = null);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByUsuarioAsync(int idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrden>> GetHistorialAsync(
        int idOrden, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountHistorialAsync(int idOrden, CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento?> GetForTransitionAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TecnicoEspecialidad>> GetTecnicosElegiblesAsync(int idOrden, int idEspecialidad, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenTecnico>> GetTecnicosAsignadosAsync(int idOrden, CancellationToken cancellationToken = default);

    Task<bool> TieneTecnicoAsignadoAsync(int idOrden, int idTecnico, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimiento>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    // ----- Verificaciones de relaciones: las necesita el servicio al crear la solicitud -----
    Task<string?> GetEstadoActivoParaSolicitudAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<bool> UsuarioExistsAsync(int idUsuario, CancellationToken cancellationToken = default);

    /// <summary>Resuelve el id de un estado por su nombre; null si el catalogo no lo tiene.</summary>
    Task<int?> GetIdEstadoPorNombreAsync(string nombre, CancellationToken cancellationToken = default);

    Task<int?> GetIdEstadoActivoPorNombreAsync(string nombre, CancellationToken cancellationToken = default);

    Task<bool> TieneOtraOrdenActivaAsync(
        int idActivo, int idOrdenExcluir, CancellationToken cancellationToken = default);

    Task<Repuesto?> GetRepuestoParaUsoAsync(int idRepuesto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RepuestoPendienteOrden>> GetRepuestosPendientesAsync(
        int idOrden, CancellationToken cancellationToken = default);

    /// <summary>Ultimo correlativo usado, para armar el codigo ORD-AAAA-NNNN.</summary>
    Task<int> GetUltimoSecuencialAsync(CancellationToken cancellationToken = default);

    // ----- Escritura -----
    /// <summary>
    /// INSERT de la orden. IdOrdenMantenimiento es ValueGeneratedNever,
    /// asi que el repositorio lo calcula con Max + 1.
    /// </summary>
    Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento> GuardarTransicionAsync(
        OrdenMantenimiento orden,
        HistorialEstadoOrden historial,
        HistorialEstadoActivo? historialActivo = null,
        CancellationToken cancellationToken = default);

    Task<OrdenTecnico> AsignarTecnicoAsync(OrdenTecnico entity, CancellationToken cancellationToken = default);

    Task<OrdenTecnico?> RegistrarHorasAsync(int idOrden, int idTecnico, decimal horas, CancellationToken cancellationToken = default);

    Task<(DetalleRepuestoOrden Detalle, CambioStock Stock)> RegistrarRepuestoConsumidoAsync(
        int idOrden, int idRepuesto, decimal cantidad, decimal costoUnitario,
        CancellationToken cancellationToken = default);

    Task<RepuestoPendienteOrden> RegistrarRepuestoPendienteAsync(
        OrdenMantenimiento orden,
        RepuestoPendienteOrden pendiente,
        HistorialEstadoOrden historial,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CambioStock>> ReanudarConPendientesAsync(
        OrdenMantenimiento orden,
        IReadOnlyDictionary<int, decimal> costosUnitarios,
        HistorialEstadoOrden historial,
        CancellationToken cancellationToken = default);
}
