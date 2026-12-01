using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Domain.DTO;
using P.Domain.Exceptions;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Infraestructure.Implementation;

/// <summary>
/// Repositorio del modulo G. Es standalone: no hereda de Repository&lt;TEntity, TKey&gt;
/// porque el alcance del Avance 1 no expone actualizar ni eliminar ordenes.
///
/// AsNoTracking en todas las lecturas: solo se consultan. Las relaciones llegan
/// cargadas con Include para que el mapper pueda aplanar sus nombres.
/// Las validaciones NO viven aqui: las hace el DTO de entrada en la capa Application.
/// </summary>
public class OrdenMantenimientoRepository : IOrdenMantenimientoRepository
{
    private readonly AppDbContext _context;

    public async Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> IniciarGeneracionPreventivaAsync(
        int idActivo, CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            // El correlativo y el id existentes son globales: reserva también su rango.
            await _context.Database.ExecuteSqlRawAsync(
                "SELECT TOP (1) [IdOrdenMantenimiento] FROM [OrdenMantenimiento] WITH (UPDLOCK, HOLDLOCK) ORDER BY [IdOrdenMantenimiento] DESC",
                cancellationToken);
            // Serializa las solicitudes del mismo vehículo antes de comprobar órdenes abiertas.
            await _context.Activo.FromSqlInterpolated(
                $"SELECT * FROM Activo WITH (UPDLOCK, HOLDLOCK) WHERE IdActivo = {idActivo}")
                .AsNoTracking().ToListAsync(cancellationToken);
            return transaction;
        }
        catch { await transaction.DisposeAsync(); throw; }
    }

    public Task<Activo?> GetActivoParaPreventivoAsync(int idActivo, CancellationToken cancellationToken = default)
        => _context.Activo.AsNoTracking().Include(a => a.EstadoActivo).Include(a => a.CategoriaActivo)
            .Include(a => a.LecturasUsoActivo.OrderByDescending(l => l.FechaLectura.Date)
                .ThenByDescending(l => l.IdLecturaUsoActivo).Take(1))
            .Include(a => a.OrdenesMantenimiento).ThenInclude(o => o.TipoMantenimiento)
            .Include(a => a.OrdenesMantenimiento).ThenInclude(o => o.EstadoOrden)
            .AsSplitQuery().SingleOrDefaultAsync(a => a.IdActivo == idActivo, cancellationToken);

    public Task<TipoMantenimiento?> GetTipoMantenimientoAsync(int idTipo, CancellationToken cancellationToken = default)
        => _context.TipoMantenimiento.AsNoTracking().SingleOrDefaultAsync(t => t.IdTipoMantenimiento == idTipo, cancellationToken);

    public Task<decimal?> GetUltimaLecturaKilometrajeAsync(int idActivo, CancellationToken cancellationToken = default)
        => _context.LecturaUsoActivo.Where(l => l.IdActivo == idActivo)
            .OrderByDescending(l => l.FechaLectura.Date).ThenByDescending(l => l.IdLecturaUsoActivo)
            .Select(l => (decimal?)l.KilometrajeAcumulado).FirstOrDefaultAsync(cancellationToken);

    public OrdenMantenimientoRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Base de todas las lecturas. El rubro G8 exige ver el codigo y el nombre del
    /// activo tambien en el listado, y el G6 pide su estado y su categoria, de modo
    /// que se include la rama completa del activo.
    /// </summary>
    private IQueryable<OrdenMantenimiento> ReadQuery
        => _context.OrdenMantenimiento
            .AsNoTracking()
            .Include(orden => orden.Activo).ThenInclude(activo => activo.CategoriaActivo)
            .Include(orden => orden.Activo).ThenInclude(activo => activo.EstadoActivo)
            .Include(orden => orden.TipoMantenimiento)
            .Include(orden => orden.EstadoOrden)
            .Include(orden => orden.HistorialesEstadoOrden
                .Where(historial => historial.IdEstadoNuevo == historial.OrdenMantenimiento.IdEstadoOrden)
                .OrderByDescending(historial => historial.FechaCambio)
                .ThenByDescending(historial => historial.IdHistorialEstadoOrden)
                .Take(1))
            .Include(orden => orden.UsuarioSolicitante);

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default)
        => await ReadQuery
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<OrdenMantenimiento> Ordenes, int Total)> BuscarAsync(
        int? idEstadoOrden, int? idActivo, int pageNumber, int pageSize,
        int? idUsuarioSolicitante, CancellationToken cancellationToken = default, bool pendientesGestion = false,
        DateTime? desde = null, DateTime? hastaExclusiva = null)
    {
        var query = ReadQuery;
        if (idUsuarioSolicitante.HasValue)
            query = query.Where(orden => orden.IdUsuarioSolicitante == idUsuarioSolicitante.Value);
        if (idEstadoOrden.HasValue)
            query = query.Where(orden => orden.IdEstadoOrden == idEstadoOrden.Value);
        if (pendientesGestion)
            query = query.Where(orden => orden.EstadoOrden.Nombre == EstadosOrden.Solicitada
                || orden.EstadoOrden.Nombre == EstadosOrden.Aprobada
                || orden.EstadoOrden.Nombre == EstadosOrden.EnEjecucion
                || orden.EstadoOrden.Nombre == EstadosOrden.EnEsperaDeRepuesto);
        if (idActivo.HasValue)
            query = query.Where(orden => orden.IdActivo == idActivo.Value);
        if (desde.HasValue)
            query = query.Where(orden => orden.FechaSolicitud >= desde.Value);
        if (hastaExclusiva.HasValue)
            query = query.Where(orden => orden.FechaSolicitud < hastaExclusiva.Value);

        var total = await query.CountAsync(cancellationToken);
        var ordenes = await query
            .OrderByDescending(orden => orden.FechaSolicitud)
            .ThenByDescending(orden => orden.IdOrdenMantenimiento)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (ordenes, total);
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByUsuarioAsync(
    int idUsuario, int pageNumber, int pageSize,
    CancellationToken cancellationToken = default)
    => await ReadQuery
        .Where(orden => orden.IdUsuarioSolicitante == idUsuario)    
        .OrderByDescending(orden => orden.FechaSolicitud)
        .ThenByDescending(orden => orden.IdOrdenMantenimiento)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    public Task<int> CountByUsuarioAsync(
        int idUsuario, CancellationToken cancellationToken = default)
        => _context.OrdenMantenimiento
            .CountAsync(orden => orden.IdUsuarioSolicitante == idUsuario, cancellationToken);

    public async Task<IReadOnlyList<HistorialEstadoOrden>> GetHistorialAsync(
        int idOrden, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
        => await _context.HistorialEstadoOrden
            .AsNoTracking()
            .Where(historial => historial.IdOrdenMantenimiento == idOrden)
            .Include(historial => historial.OrdenMantenimiento)
            .Include(historial => historial.EstadoAnterior)
            .Include(historial => historial.EstadoNuevo)
            .Include(historial => historial.Usuario)
            .OrderByDescending(historial => historial.FechaCambio)
            .ThenByDescending(historial => historial.IdHistorialEstadoOrden)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<int> CountHistorialAsync(
        int idOrden, CancellationToken cancellationToken = default)
        => _context.HistorialEstadoOrden.CountAsync(
            historial => historial.IdOrdenMantenimiento == idOrden, cancellationToken);

    public async Task<OrdenMantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await ReadQuery
            .Include(orden => orden.OrdenTecnicos)
                .ThenInclude(asignacion => asignacion.Tecnico)
            .Include(orden => orden.TipoMantenimiento)
                .ThenInclude(tipo => tipo.EspecialidadRequerida)
            .Include(orden => orden.RepuestosUtilizados)
                .ThenInclude(usados => usados.DetallesRepuestoOrden)
                    .ThenInclude(detalle => detalle.Repuesto)
            .Include(orden => orden.RepuestosPendientesOrden)
                .ThenInclude(pendiente => pendiente.Repuesto)
            .AsSplitQuery()
            .SingleOrDefaultAsync(orden => orden.IdOrdenMantenimiento == id, cancellationToken);

    public Task<OrdenMantenimiento?> GetForTransitionAsync(int id, CancellationToken cancellationToken = default)
        => _context.OrdenMantenimiento
            .Include(orden => orden.TipoMantenimiento)
            .Include(orden => orden.EstadoOrden)
            .Include(orden => orden.Activo)
                .ThenInclude(activo => activo.EstadoActivo)
            .Include(orden => orden.OrdenTecnicos)
            .Include(orden => orden.RepuestosUtilizados)
                .ThenInclude(usados => usados.DetallesRepuestoOrden)
            .Include(orden => orden.RepuestosPendientesOrden)
            .AsSplitQuery()
            .SingleOrDefaultAsync(orden => orden.IdOrdenMantenimiento == id, cancellationToken);

    public async Task<IReadOnlyList<TecnicoEspecialidad>> GetTecnicosElegiblesAsync(
        int idOrden, int idEspecialidad, CancellationToken cancellationToken = default)
        => await _context.TecnicoEspecialidad
            .AsNoTracking()
            .Include(te => te.Tecnico)
            .Include(te => te.Especialidad)
            .Where(te => te.IdEspecialidad == idEspecialidad
                && te.Tecnico.Activo && te.Tecnico.Disponible
                && !te.Tecnico.OrdenTecnicos.Any(ot => ot.IdOrdenMantenimiento == idOrden))
            .OrderBy(te => te.Tecnico.NombreCompleto)
            .ThenBy(te => te.IdTecnico)
            .ToListAsync(cancellationToken);

    public Task<bool> TieneTecnicoAsignadoAsync(int idOrden, int idTecnico, CancellationToken cancellationToken = default)
        => _context.OrdenTecnico.AnyAsync(
            ot => ot.IdOrdenMantenimiento == idOrden && ot.IdTecnico == idTecnico, cancellationToken);

    public async Task<IReadOnlyList<OrdenTecnico>> GetTecnicosAsignadosAsync(int idOrden, CancellationToken cancellationToken = default)
        => await _context.OrdenTecnico
            .AsNoTracking()
            .Where(ot => ot.IdOrdenMantenimiento == idOrden)
            .Include(ot => ot.Tecnico)
            .Include(ot => ot.OrdenMantenimiento).ThenInclude(orden => orden.TipoMantenimiento)
                .ThenInclude(tipo => tipo.EspecialidadRequerida)
            .OrderBy(ot => ot.Tecnico.NombreCompleto).ThenBy(ot => ot.IdTecnico)
            .ToListAsync(cancellationToken);

    public async Task<OrdenTecnico> AsignarTecnicoAsync(OrdenTecnico entity, CancellationToken cancellationToken = default)
    {
        await _context.OrdenTecnico.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<OrdenTecnico?> RegistrarHorasAsync(int idOrden, int idTecnico, decimal horas, CancellationToken cancellationToken = default)
    {
        var asignacion = _context.OrdenTecnico
            .Where(ot => ot.IdOrdenMantenimiento == idOrden && ot.IdTecnico == idTecnico);
        // Suma atómica: conserva registros concurrentes y verifica el estado al escribir.
        var updated = await asignacion
            .Where(ot => ot.OrdenMantenimiento.EstadoOrden.Nombre == "En Ejecución")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(ot => ot.HorasTrabajadas, ot => ot.HorasTrabajadas + horas), cancellationToken);
        return updated == 0 ? null : await asignacion.AsNoTracking().SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
        => await ReadQuery
            .OrderByDescending(orden => orden.Codigo)
            .ThenBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        => await ReadQuery
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    // El conteo se resuelve con COUNT(*) en SQL Server: nunca cargando la coleccion.
    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _context.OrdenMantenimiento.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimiento>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        => await ReadQuery
            .Where(orden => orden.Codigo.Contains(codigo))
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
        => await ReadQuery
            .Where(orden => orden.IdActivo == idActivo)
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
        => await ReadQuery
            .Where(orden => orden.IdTipoMantenimiento == idTipoMantenimiento)
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimiento>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
        => await ReadQuery
            .Where(orden => orden.IdEstadoOrden == idEstadoOrden)
            .OrderBy(orden => orden.IdOrdenMantenimiento)
            .ToListAsync(cancellationToken);

    // =====================================================================
    // Verificaciones de relaciones (AnyAsync: no traen filas, solo[bool>)
    // =====================================================================

    // Un activo dado de baja logica (Eliminado = 1) no admite nuevas solicitudes.
    public Task<string?> GetEstadoActivoParaSolicitudAsync(int idActivo, CancellationToken cancellationToken = default)
        => _context.Activo.Where(activo => activo.IdActivo == idActivo && !activo.Eliminado)
            .Select(activo => (string?)activo.EstadoActivo.Nombre).SingleOrDefaultAsync(cancellationToken);

    public Task<bool> UsuarioExistsAsync(int idUsuario, CancellationToken cancellationToken = default)
        => _context.Usuario.AnyAsync(usuario => usuario.IdUsuario == idUsuario && usuario.Activo, cancellationToken);

    /// <summary>
    /// Resuelve el id del estado inicial por su NOMBRE y no por un numero fijo:
    /// si el catalogo cambiara de id, la creacion seguiria funcionando.
    /// SQL: SELECT IdEstadoOrden FROM EstadoOrden WHERE Nombre = @nombre
    /// </summary>
    public async Task<int?> GetIdEstadoPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        => await _context.EstadoOrden
            .Where(estado => estado.Nombre == nombre)
            .Select(estado => (int?)estado.IdEstadoOrden)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<int?> GetIdEstadoActivoPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        => _context.EstadoActivo
            .Where(estado => estado.Nombre == nombre)
            .Select(estado => (int?)estado.IdEstadoActivo)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> TieneOtraOrdenActivaAsync(
        int idActivo,
        int idOrdenExcluir,
        CancellationToken cancellationToken = default)
        => _context.OrdenMantenimiento.AnyAsync(
            orden => orden.IdActivo == idActivo
                && orden.IdOrdenMantenimiento != idOrdenExcluir
                && (orden.EstadoOrden.Nombre == "En Ejecución"
                    || orden.EstadoOrden.Nombre == "En Espera de Repuesto"),
            cancellationToken);

    public Task<Repuesto?> GetRepuestoParaUsoAsync(
        int idRepuesto,
        CancellationToken cancellationToken = default)
        => _context.Repuesto
            .Include(repuesto => repuesto.RepuestoProveedores)
            .SingleOrDefaultAsync(repuesto => repuesto.IdRepuesto == idRepuesto, cancellationToken);

    public async Task<IReadOnlyList<RepuestoPendienteOrden>> GetRepuestosPendientesAsync(
        int idOrden,
        CancellationToken cancellationToken = default)
        => await _context.RepuestoPendienteOrden
            .AsNoTracking()
            .Where(pendiente => pendiente.IdOrdenMantenimiento == idOrden
                && pendiente.Estado == "Pendiente")
            .Include(pendiente => pendiente.Repuesto)
                .ThenInclude(repuesto => repuesto.RepuestoProveedores)
            .OrderBy(pendiente => pendiente.IdRepuestoPendienteOrden)
            .ToListAsync(cancellationToken);

    /// <summary>
    /// Ultimo correlativo usado, para que el servicio arme el codigo ORD-AAAA-NNNN.
    /// SQL: SELECT TOP 1 Codigo FROM OrdenMantenimiento ORDER BY IdOrdenMantenimiento DESC
    /// </summary>
    public async Task<int> GetUltimoSecuencialAsync(CancellationToken cancellationToken = default)
    {
        var ultimo = await _context.OrdenMantenimiento
            .OrderByDescending(orden => orden.IdOrdenMantenimiento)
            .Select(orden => orden.Codigo)
            .FirstOrDefaultAsync(cancellationToken);

        return int.TryParse(ultimo?.Split('-').Last(), out var secuencial) ? secuencial : 0;
    }

    // =====================================================================
    // Escritura
    // =====================================================================

    /// <summary>
    /// IdOrdenMantenimiento es ValueGeneratedNever (no es IDENTITY en la migracion):
    /// el siguiente numero se calcula con LINQ sobre Max.
    /// SQL: SELECT MAX(IdOrdenMantenimiento) FROM OrdenMantenimiento
    /// </summary>
    public async Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        cancellationToken.ThrowIfCancellationRequested();

        var lastId = await _context.OrdenMantenimiento
            .MaxAsync(orden => (int?)orden.IdOrdenMantenimiento, cancellationToken) ?? 0;

        entity.IdOrdenMantenimiento = lastId + 1;

        await _context.OrdenMantenimiento.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<OrdenMantenimiento> GuardarTransicionAsync(
        OrdenMantenimiento orden,
        HistorialEstadoOrden historial,
        HistorialEstadoActivo? historialActivo = null,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable,
            cancellationToken);
        var baseAnterior = orden.Activo.KilometrajeUltimoPreventivo;
        try
        {
            if (orden.TipoMantenimiento?.Modalidad == "Preventivo"
                && historial.IdEstadoNuevo == await GetIdEstadoPorNombreAsync(
                    P.Domain.MaintenanceOrders.EstadosOrden.Completada, cancellationToken))
            {
                var lectura = await GetUltimaLecturaKilometrajeAsync(orden.IdActivo, cancellationToken);
                if (lectura is null || lectura < baseAnterior)
                    throw new BusinessValidationException("Se requiere una lectura de kilometraje válida para completar el preventivo.",
                        new Dictionary<string, string[]> { ["KilometrajeAcumulado"] = ["Registre una lectura igual o mayor a la base preventiva."] });
                orden.Activo.KilometrajeUltimoPreventivo = lectura.Value;
            }
            historial.IdHistorialEstadoOrden =
                await _context.HistorialEstadoOrden.MaxAsync(
                    item => (int?)item.IdHistorialEstadoOrden, cancellationToken) + 1 ?? 1;

            await _context.HistorialEstadoOrden.AddAsync(historial, cancellationToken);
            if (historialActivo is not null)
            {
                historialActivo.IdHistorialEstadoActivo =
                    await _context.HistorialEstadoActivo.MaxAsync(
                        item => (int?)item.IdHistorialEstadoActivo, cancellationToken) + 1 ?? 1;
                await _context.HistorialEstadoActivo.AddAsync(historialActivo, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return orden;
        }
        catch
        {
            orden.Activo.KilometrajeUltimoPreventivo = baseAnterior;
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<(DetalleRepuestoOrden Detalle, CambioStock Stock)> RegistrarRepuestoConsumidoAsync(
        int idOrden,
        int idRepuesto,
        decimal cantidad,
        decimal costoUnitario,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            var ordenEnEjecucion = await _context.OrdenMantenimiento.AnyAsync(
                orden => orden.IdOrdenMantenimiento == idOrden
                    && orden.EstadoOrden.Nombre == "En Ejecución",
                cancellationToken);
            if (!ordenEnEjecucion)
                throw new ConflictException("La orden debe estar En Ejecución para registrar repuestos.");

            var anterior = await _context.Repuesto.FromSqlInterpolated(
                $"SELECT * FROM [Repuesto] WITH (UPDLOCK) WHERE [IdRepuesto] = {idRepuesto}")
                .AsNoTracking().Select(r => r.StockActual).SingleAsync(cancellationToken);

            var actualizado = await _context.Repuesto
                .Where(repuesto => repuesto.IdRepuesto == idRepuesto
                    && repuesto.StockActual >= cantidad)
                .ExecuteUpdateAsync(setters => setters.SetProperty(
                    repuesto => repuesto.StockActual,
                    repuesto => repuesto.StockActual - cantidad), cancellationToken);

            if (actualizado == 0)
            {
                var disponible = await _context.Repuesto
                    .Where(repuesto => repuesto.IdRepuesto == idRepuesto)
                    .Select(repuesto => repuesto.StockActual)
                    .SingleAsync(cancellationToken);
                throw new StockInsuficienteException(disponible, cantidad);
            }

            var cabecera = await _context.RepuestosUtilizados.SingleOrDefaultAsync(
                usados => usados.IdOrdenMantenimiento == idOrden, cancellationToken);
            if (cabecera is null)
            {
                cabecera = new RepuestosUtilizados
                {
                    IdRepuestosUtilizados = await _context.RepuestosUtilizados.MaxAsync(
                        usados => (int?)usados.IdRepuestosUtilizados, cancellationToken) + 1 ?? 1,
                    IdOrdenMantenimiento = idOrden,
                    FechaRegistro = DateTime.UtcNow,
                    CostoTotal = 0m
                };
                await _context.RepuestosUtilizados.AddAsync(cabecera, cancellationToken);
            }

            var detalle = new DetalleRepuestoOrden
            {
                IdDetalleRepuestoOrden = await _context.DetalleRepuestoOrden.MaxAsync(
                    item => (int?)item.IdDetalleRepuestoOrden, cancellationToken) + 1 ?? 1,
                IdRepuestosUtilizados = cabecera.IdRepuestosUtilizados,
                IdRepuesto = idRepuesto,
                Cantidad = cantidad,
                CostoUnitarioAplicado = costoUnitario,
                FechaUso = DateTime.UtcNow
            };
            await _context.DetalleRepuestoOrden.AddAsync(detalle, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            var stock = await _context.Repuesto.AsNoTracking().Where(r => r.IdRepuesto == idRepuesto)
                .Select(r => new CambioStock(r.IdRepuesto, r.Codigo, r.Nombre,
                    anterior, r.StockActual, r.StockMinimo, r.StockMinimo))
                .SingleAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return (detalle, stock);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<RepuestoPendienteOrden> RegistrarRepuestoPendienteAsync(
        OrdenMantenimiento orden,
        RepuestoPendienteOrden pendiente,
        HistorialEstadoOrden historial,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            var ordenEnEjecucion = await _context.OrdenMantenimiento.AnyAsync(
                item => item.IdOrdenMantenimiento == orden.IdOrdenMantenimiento
                    && item.EstadoOrden.Nombre == "En Ejecución",
                cancellationToken);
            if (!ordenEnEjecucion)
                throw new ConflictException("La orden debe estar En Ejecución para registrar repuestos.");

            pendiente.IdRepuestoPendienteOrden = await _context.RepuestoPendienteOrden.MaxAsync(
                item => (int?)item.IdRepuestoPendienteOrden, cancellationToken) + 1 ?? 1;
            historial.IdHistorialEstadoOrden = await _context.HistorialEstadoOrden.MaxAsync(
                item => (int?)item.IdHistorialEstadoOrden, cancellationToken) + 1 ?? 1;

            await _context.RepuestoPendienteOrden.AddAsync(pendiente, cancellationToken);
            await _context.HistorialEstadoOrden.AddAsync(historial, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return pendiente;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<CambioStock>> ReanudarConPendientesAsync(
        OrdenMantenimiento orden,
        IReadOnlyDictionary<int, decimal> costosUnitarios,
        HistorialEstadoOrden historial,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            var ordenEnEspera = await _context.OrdenMantenimiento.AnyAsync(
                item => item.IdOrdenMantenimiento == orden.IdOrdenMantenimiento
                    && item.EstadoOrden.Nombre == "En Espera de Repuesto",
                cancellationToken);
            if (!ordenEnEspera)
                throw new ConflictException("La orden debe estar En Espera de Repuesto para reanudarla.");

            var pendientes = await _context.RepuestoPendienteOrden
                .Where(item => item.IdOrdenMantenimiento == orden.IdOrdenMantenimiento
                    && item.Estado == "Pendiente")
                .Include(item => item.Repuesto)
                .OrderBy(item => item.IdRepuestoPendienteOrden)
                .ToListAsync(cancellationToken);
            if (pendientes.Count == 0)
                throw new ConflictException("La orden no tiene repuestos pendientes para reanudar.");

            foreach (var grupo in pendientes.GroupBy(item => item.IdRepuesto))
            {
                var requerido = grupo.Sum(item => item.CantidadPendiente);
                var repuesto = grupo.First().Repuesto;
                if (repuesto.StockActual < requerido)
                    throw new StockInsuficienteException(repuesto.StockActual, requerido);
                if (!costosUnitarios.ContainsKey(grupo.Key))
                    throw new ConflictException("No se pudo determinar el costo del repuesto pendiente.");
            }

            var cabecera = await _context.RepuestosUtilizados.SingleOrDefaultAsync(
                usados => usados.IdOrdenMantenimiento == orden.IdOrdenMantenimiento,
                cancellationToken);
            if (cabecera is null)
            {
                cabecera = new RepuestosUtilizados
                {
                    IdRepuestosUtilizados = await _context.RepuestosUtilizados.MaxAsync(
                        usados => (int?)usados.IdRepuestosUtilizados, cancellationToken) + 1 ?? 1,
                    IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                    FechaRegistro = DateTime.UtcNow,
                    CostoTotal = 0m
                };
                await _context.RepuestosUtilizados.AddAsync(cabecera, cancellationToken);
            }

            var siguienteDetalle = await _context.DetalleRepuestoOrden.MaxAsync(
                item => (int?)item.IdDetalleRepuestoOrden, cancellationToken) ?? 0;
            var fecha = DateTime.UtcNow;
            foreach (var pendiente in pendientes)
            {
                var detalle = new DetalleRepuestoOrden
                {
                    IdDetalleRepuestoOrden = ++siguienteDetalle,
                    IdRepuestosUtilizados = cabecera.IdRepuestosUtilizados,
                    IdRepuesto = pendiente.IdRepuesto,
                    Cantidad = pendiente.CantidadPendiente,
                    CostoUnitarioAplicado = costosUnitarios[pendiente.IdRepuesto],
                    FechaUso = fecha
                };
                pendiente.Estado = "Atendido";
                await _context.DetalleRepuestoOrden.AddAsync(detalle, cancellationToken);
            }

            var cambios = new List<CambioStock>();
            foreach (var grupo in pendientes.GroupBy(item => item.IdRepuesto))
            {
                var repuesto = grupo.First().Repuesto;
                var anterior = repuesto.StockActual;
                repuesto.StockActual -= grupo.Sum(item => item.CantidadPendiente);
                cambios.Add(new CambioStock(repuesto.IdRepuesto, repuesto.Codigo, repuesto.Nombre,
                    anterior, repuesto.StockActual, repuesto.StockMinimo, repuesto.StockMinimo));
            }

            historial.IdHistorialEstadoOrden = await _context.HistorialEstadoOrden.MaxAsync(
                item => (int?)item.IdHistorialEstadoOrden, cancellationToken) + 1 ?? 1;
            await _context.HistorialEstadoOrden.AddAsync(historial, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return cambios;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
