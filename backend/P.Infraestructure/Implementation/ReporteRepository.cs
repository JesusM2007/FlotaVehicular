using Microsoft.EntityFrameworkCore;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

public class ReporteRepository(AppDbContext context) : IReporteRepository
{
    public async Task<(IReadOnlyList<OrdenesPorEstadoDashboardDto> Estados, int TotalOrdenes)> GetOrdenesPorEstadoAsync(
        DateTime? desde, DateTime? hastaExclusiva, CancellationToken cancellationToken = default)
    {
        var conteos = context.OrdenMantenimiento.AsNoTracking()
            .Where(o => (!desde.HasValue || o.FechaSolicitud >= desde.Value)
                && (!hastaExclusiva.HasValue || o.FechaSolicitud < hastaExclusiva.Value))
            .GroupBy(o => o.IdEstadoOrden)
            .Select(g => new { IdEstadoOrden = g.Key, Cantidad = (int?)g.Count() });
        // El LEFT JOIN produce NULL para los estados sin órdenes, incluso si COUNT(*) nunca es NULL.
        var filas = await (from estado in context.EstadoOrden.AsNoTracking()
                           join conteo in conteos on estado.IdEstadoOrden equals conteo.IdEstadoOrden into grupo
                           from conteo in grupo.DefaultIfEmpty()
                           orderby estado.IdEstadoOrden
                           select new
                           {
                               Estado = new OrdenesPorEstadoDashboardDto
                               {
                                   IdEstadoOrden = estado.IdEstadoOrden, Nombre = estado.Nombre,
                                   Cantidad = conteo.Cantidad ?? 0
                               },
                               TotalOrdenes = conteos.Sum(c => c.Cantidad) ?? 0
                           }).ToListAsync(cancellationToken);
        return (filas.Select(f => f.Estado).ToArray(), filas.FirstOrDefault()?.TotalOrdenes ?? 0);
    }

    // Un reporte histórico también permite consultar vehículos dados de baja lógica.
    public Task<VehiculoHistorialDto?> GetVehiculoAsync(int idActivo, CancellationToken cancellationToken = default)
        => context.Activo.AsNoTracking().Where(a => a.IdActivo == idActivo)
            .Select(a => new VehiculoHistorialDto
            {
                IdActivo = a.IdActivo, Codigo = a.Codigo, Nombre = a.Nombre,
                Categoria = a.CategoriaActivo.Nombre, EstadoActual = a.EstadoActivo.Nombre,
                FechaAdquisicion = a.FechaAdquisicion, FechaRegistro = a.FechaRegistro
            }).SingleOrDefaultAsync(cancellationToken);

    // El permiso depende de la relación con el vehículo, independientemente del período.
    public Task<bool> TieneAccesoAsync(int idActivo, int idUsuario, CancellationToken cancellationToken = default)
        => context.OrdenMantenimiento.AnyAsync(o => o.IdActivo == idActivo
            && o.IdUsuarioSolicitante == idUsuario, cancellationToken);

    private IQueryable<OrdenMantenimiento> OrdenesPeriodo(int idActivo, DateTime? desde,
        DateTime? hastaExclusiva, int? idUsuario)
        => context.OrdenMantenimiento.AsNoTracking().Where(o => o.IdActivo == idActivo
            && (!idUsuario.HasValue || o.IdUsuarioSolicitante == idUsuario.Value)
            && (!desde.HasValue || o.FechaSolicitud >= desde.Value)
            && (!hastaExclusiva.HasValue || o.FechaSolicitud < hastaExclusiva.Value));

    public async Task<ResumenHistorialActivoDto> GetResumenHistorialAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default)
    {
        var ordenes = OrdenesPeriodo(idActivo, desde, hastaExclusiva, idUsuario);
        var porTipo = ordenes.GroupBy(o => new { o.IdTipoMantenimiento, o.TipoMantenimiento.Nombre })
            .Select(g => new
            {
                IdTipoMantenimiento = (int?)g.Key.IdTipoMantenimiento,
                TipoMantenimiento = (string?)g.Key.Nombre,
                TotalOrdenes = g.Count(),
                OrdenesCompletadas = g.Count(o => o.EstadoOrden.Nombre == EstadosOrden.Completada)
            });
        var totales = ordenes.GroupBy(o => o.IdActivo)
            .Select(g => new
            {
                IdTipoMantenimiento = (int?)null,
                TipoMantenimiento = (string?)null,
                TotalOrdenes = g.Count(),
                OrdenesCompletadas = g.Count(o => o.EstadoOrden.Nombre == EstadosOrden.Completada)
            });

        // La fila de totales no tiene tipo. UNION ALL mantiene ambos niveles en una sola consulta SQL.
        var filas = await porTipo.Concat(totales)
            .OrderBy(f => f.TipoMantenimiento).ThenBy(f => f.IdTipoMantenimiento)
            .ToListAsync(cancellationToken);
        var total = filas.SingleOrDefault(f => f.IdTipoMantenimiento is null);
        return new ResumenHistorialActivoDto
        {
            TotalOrdenes = total?.TotalOrdenes ?? 0,
            OrdenesCompletadas = total?.OrdenesCompletadas ?? 0,
            OrdenesPorTipo = filas.Where(f => f.IdTipoMantenimiento.HasValue)
                .Select(f => new OrdenesPorTipoHistorialDto
                {
                    IdTipoMantenimiento = f.IdTipoMantenimiento!.Value,
                    TipoMantenimiento = f.TipoMantenimiento!,
                    TotalOrdenes = f.TotalOrdenes,
                    OrdenesCompletadas = f.OrdenesCompletadas
                }).ToArray()
        };
    }

    public async Task<IReadOnlyList<EventoHistorialActivoDto>> GetEventosAsync(int idActivo,
        DateTime? desde, DateTime? hastaExclusiva, int? idUsuario, CancellationToken cancellationToken = default)
    {
        var ordenes = await OrdenesPeriodo(idActivo, desde, hastaExclusiva, idUsuario)
            .Select(o => new EventoHistorialActivoDto
            {
                TipoEvento = "OrdenMantenimiento", FechaEvento = o.FechaSolicitud, IdActivo = o.IdActivo,
                IdOrdenMantenimiento = o.IdOrdenMantenimiento, CodigoOrden = o.Codigo,
                TipoMantenimiento = o.TipoMantenimiento.Nombre, EstadoOrden = o.EstadoOrden.Nombre,
                FechaSolicitud = o.FechaSolicitud, FechaCierre = o.FechaCierre
            }).ToListAsync(cancellationToken);
        var cambios = await context.HistorialEstadoActivo.AsNoTracking()
            .Where(h => h.IdActivo == idActivo
                && (!idUsuario.HasValue || (h.OrdenMantenimiento != null
                    && h.OrdenMantenimiento.IdUsuarioSolicitante == idUsuario.Value))
                && (!desde.HasValue || h.FechaCambio >= desde.Value)
                && (!hastaExclusiva.HasValue || h.FechaCambio < hastaExclusiva.Value))
            .Select(h => new EventoHistorialActivoDto
            {
                TipoEvento = "CambioEstado", FechaEvento = h.FechaCambio, IdActivo = h.IdActivo,
                IdHistorialEstadoActivo = h.IdHistorialEstadoActivo, IdOrdenMantenimiento = h.IdOrdenMantenimiento,
                CodigoOrden = h.OrdenMantenimiento == null ? null : h.OrdenMantenimiento.Codigo,
                EstadoAnterior = h.EstadoAnterior.Nombre, EstadoNuevo = h.EstadoNuevo.Nombre,
                IdUsuario = h.IdUsuario, Usuario = h.Usuario.NombreCompleto, Observacion = h.Observacion
            }).ToListAsync(cancellationToken);
        return ordenes.Concat(cambios).ToArray();
    }
}
