using P.Domain.DTO;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public class FakeReporteRepository : IReporteRepository
{
    public Dictionary<int, VehiculoHistorialDto> Vehiculos { get; } = [];
    public Dictionary<int, (int Tipo, int Usuario)> Ordenes { get; } = [];
    public List<EventoHistorialActivoDto> Eventos { get; } = [];
    public int Calls;
    public Task<VehiculoHistorialDto?> GetVehiculoAsync(int idActivo, CancellationToken cancellationToken = default)
    { Calls++; return Task.FromResult(Vehiculos.GetValueOrDefault(idActivo)); }
    public Task<bool> TieneAccesoAsync(int idActivo, int idUsuario, CancellationToken cancellationToken = default)
        => Task.FromResult(Eventos.Any(e => e.IdActivo == idActivo && e.TipoEvento == "OrdenMantenimiento"
            && Ordenes[e.IdOrdenMantenimiento!.Value].Usuario == idUsuario));

    private IEnumerable<EventoHistorialActivoDto> Filtrar(int idActivo, DateTime? desde, DateTime? hasta, int? usuario)
        => Eventos.Where(e => e.IdActivo == idActivo && (!desde.HasValue || e.FechaEvento >= desde)
            && (!hasta.HasValue || e.FechaEvento < hasta)
            && (!usuario.HasValue || (e.IdOrdenMantenimiento.HasValue
                && Ordenes[e.IdOrdenMantenimiento.Value].Usuario == usuario)));

    public Task<IReadOnlyList<OrdenesPorTipoHistorialDto>> GetResumenPorTipoAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<OrdenesPorTipoHistorialDto>>(Filtrar(idActivo, desde, hastaExclusiva, idUsuario)
            .Where(e => e.TipoEvento == "OrdenMantenimiento")
            .GroupBy(e => (Id: Ordenes[e.IdOrdenMantenimiento!.Value].Tipo, Nombre: e.TipoMantenimiento!))
            .Select(g => new OrdenesPorTipoHistorialDto { IdTipoMantenimiento = g.Key.Id, TipoMantenimiento = g.Key.Nombre,
                TotalOrdenes = g.Count(), OrdenesCompletadas = g.Count(e => e.EstadoOrden == EstadosOrden.Completada) })
            .OrderBy(g => g.TipoMantenimiento).ToArray());
    public Task<IReadOnlyList<EventoHistorialActivoDto>> GetEventosAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<EventoHistorialActivoDto>>(Filtrar(idActivo, desde, hastaExclusiva, idUsuario).ToArray());
}
