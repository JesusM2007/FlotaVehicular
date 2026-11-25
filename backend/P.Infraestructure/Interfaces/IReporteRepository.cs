using P.Domain.DTO;

namespace P.Infraestructure.Interfaces;

public interface IReporteRepository
{
    Task<VehiculoHistorialDto?> GetVehiculoAsync(int idActivo, CancellationToken cancellationToken = default);
    Task<bool> TieneAccesoAsync(int idActivo, int idUsuario, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrdenesPorTipoHistorialDto>> GetResumenPorTipoAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventoHistorialActivoDto>> GetEventosAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default);
}
