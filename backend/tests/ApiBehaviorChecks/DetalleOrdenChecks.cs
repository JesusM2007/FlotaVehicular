using System.Data.Common;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Data;
using P.Infraestructure.Implementation;
using P.Infraestructure.Interfaces;

public static class DetalleOrdenChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var admin = tokens.CreateToken(1, "admin", "Admin", "Administrador").Token;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        var propietario = tokens.CreateToken(3, "propietario", "Propietario", "Solicitante/Consulta").Token;
        var ajeno = tokens.CreateToken(4, "ajeno", "Ajeno", "Solicitante/Consulta").Token;
        using var create = new HttpRequestMessage(HttpMethod.Post, "api/OrdenesMantenimiento")
        {
            Content = JsonContent.Create(new { IdActivo = 1, IdTipoMantenimiento = 1, Motivo = "Verificar detalle completo", Prioridad = "Alta" })
        };
        create.Headers.Authorization = new AuthenticationHeaderValue("Bearer", propietario);
        using var created = await client.SendAsync(create);
        check((int)created.StatusCode == 201, "Detalle: no se pudo crear la orden de prueba.");
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var orden = (await repository.GetByIdAsync(13))!;
        orden.FechaSolicitud = DateTime.Now.Date.AddDays(-20);
        orden.IdEstadoOrden = 3;
        orden.EstadoOrden = new EstadoOrden { Nombre = EstadosOrden.EnEjecucion };
        orden.TipoMantenimiento.EspecialidadRequerida = new Especialidad { Nombre = "Mecánica" };
        orden.OrdenTecnicos = [new OrdenTecnico
        {
            IdTecnico = 7, IdOrdenMantenimiento = 13, OrdenMantenimiento = orden,
            Tecnico = new Tecnico { NombreCompleto = "Ana", TarifaHora = 9999m },
            HorasTrabajadas = 2.5m, TarifaHoraAplicada = 100m
        }];
        var repuesto = new Repuesto { IdRepuesto = 30, Codigo = "REP-030", Nombre = "Filtro", UnidadMedida = "Unidad", StockActual = 4m };
        orden.RepuestosUtilizados = new RepuestosUtilizados
        {
            DetallesRepuestoOrden = [new DetalleRepuestoOrden { IdRepuesto = 30, Repuesto = repuesto, Cantidad = 2m, CostoUnitarioAplicado = 50m }]
        };
        orden.RepuestosPendientesOrden = [
            new RepuestoPendienteOrden { IdRepuesto = 30, Repuesto = repuesto, CantidadPendiente = 10m, Estado = "Pendiente" },
            new RepuestoPendienteOrden { IdRepuesto = 30, Repuesto = repuesto, CantidadPendiente = 3m, Estado = "Atendido" }];
        orden.HistorialesEstadoOrden = [
            new HistorialEstadoOrden { IdEstadoNuevo = 3, FechaCambio = DateTime.Now.Date.AddDays(-10) },
            new HistorialEstadoOrden { IdEstadoNuevo = 3, FechaCambio = DateTime.Now.Date.AddDays(-4) },
            new HistorialEstadoOrden { IdEstadoNuevo = 6, FechaCambio = DateTime.Now.Date.AddDays(-1) }];

        async Task<JsonElement> Get(string? token, int status = 200, string path = "api/OrdenesMantenimiento/13")
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Detalle: esperaba {status}, recibió {response.StatusCode}: {json}");
            return JsonDocument.Parse(json).RootElement.Clone();
        }
        foreach (var (token, rol) in new[] { (admin, "Administrador"), (coordinador, "Coordinador/Técnico"), (propietario, "Solicitante/Consulta") })
        {
            var data = (await Get(token)).GetProperty("data");
            var tecnico = data.GetProperty("tecnicos")[0];
            check(tecnico.GetProperty("idTecnico").GetInt32() == 7 && tecnico.GetProperty("nombreCompleto").GetString() == "Ana"
                && tecnico.GetProperty("nombreEspecialidad").GetString() == "Mecánica", "Detalle: datos del técnico incorrectos.");
            check(tecnico.GetProperty("tarifaHoraAplicada").GetDecimal() == 100m && tecnico.GetProperty("horasTrabajadas").GetDecimal() == 2.5m
                && tecnico.GetProperty("costoManoObra").GetDecimal() == 250m, "Detalle: tarifa histórica o costo incorrecto.");
            var consumidos = data.GetProperty("repuestosConsumidos");
            var pendientes = data.GetProperty("repuestosPendientes");
            check(consumidos.GetArrayLength() == 1 && consumidos[0].GetProperty("cantidad").GetDecimal() == 2m
                && consumidos[0].GetProperty("costoUnitarioAplicado").GetDecimal() == 50m
                && consumidos[0].GetProperty("subtotal").GetDecimal() == 100m
                && consumidos[0].GetProperty("estado").GetString() == "Consumido", "Detalle: consumos incorrectos.");
            check(pendientes.GetArrayLength() == 1 && pendientes[0].GetProperty("cantidad").GetDecimal() == 10m
                && pendientes[0].GetProperty("costoUnitarioAplicado").ValueKind == JsonValueKind.Null
                && pendientes[0].GetProperty("subtotal").GetDecimal() == 0m
                && pendientes[0].GetProperty("estado").GetString() == "Pendiente", "Detalle: pendientes incorrectos.");
            check(data.GetProperty("cantidadTecnicos").GetInt32() == 1 && data.GetProperty("totalHoras").GetDecimal() == 2.5m
                && data.GetProperty("costoManoObra").GetDecimal() == 250m && data.GetProperty("subtotalRepuestos").GetDecimal() == 100m
                && data.GetProperty("costoTotal").GetDecimal() == 350m, "Detalle: totales incorrectos o se sumaron pendientes.");
            check(data.GetProperty("diasEnEstadoActual").GetInt32() == 4 && data.GetProperty("diasTranscurridos").GetInt32() == 20,
                "Detalle: no seleccionó el último cambio al estado actual.");
            check(data.GetProperty("accionesDisponibles").EnumerateArray().Select(a => a.GetString())
                .SequenceEqual(MaquinaEstadosOrden.ObtenerAccionesDisponibles(EstadosOrden.EnEjecucion, rol)), "Detalle: acciones incorrectas.");
        }
        const string buscar = "api/OrdenesMantenimiento/buscar";
        var pendientesGestion = (await Get(coordinador, path: $"{buscar}?pendientesGestion=true")).GetProperty("data");
        check(pendientesGestion.GetArrayLength() == 1
            && pendientesGestion[0].GetProperty("diasEnEstadoActual").GetInt32() == 4
            && pendientesGestion[0].GetProperty("diasTranscurridos").GetInt32() == 20,
            "Listado: debe mostrar los días en el estado actual sin alterar los días desde la solicitud.");
        check((await Get(ajeno, path: buscar)).GetProperty("data").GetArrayLength() == 0,
            "Listado: expuso solicitudes de otro usuario.");
        check(orden.HistorialesEstadoOrden.Count == 3 && repuesto.StockActual == 4m, "Detalle: la lectura modificó historial o inventario.");
        orden.HistorialesEstadoOrden.Clear();
        var fallback = (await Get(admin)).GetProperty("data");
        check(fallback.GetProperty("diasEnEstadoActual").GetInt32() == 20, "Detalle: no usa FechaSolicitud sin historial.");
        orden.HistorialesEstadoOrden.Add(new HistorialEstadoOrden { IdEstadoNuevo = 3, FechaCambio = DateTime.Now.AddDays(2) });
        check((await Get(admin)).GetProperty("data").GetProperty("diasEnEstadoActual").GetInt32() == 0, "Detalle: días negativos.");
        orden.HistorialesEstadoOrden.Clear();
        orden.HistorialesEstadoOrden.Add(new HistorialEstadoOrden { IdEstadoNuevo = 3, FechaCambio = DateTime.UtcNow.AddDays(-2) });
        check((await Get(admin)).GetProperty("data").GetProperty("diasEnEstadoActual").GetInt32()
            == MapsterConfig.DiasTranscurridos(orden.HistorialesEstadoOrden.Single().FechaCambio), "Detalle: fecha UTC inconsistente.");
        orden.IdEstadoOrden = 4;
        orden.EstadoOrden.Nombre = EstadosOrden.Completada;
        check((await Get(coordinador, path: $"{buscar}?pendientesGestion=true")).GetProperty("data").GetArrayLength() == 0
            && (await Get(coordinador, path: $"{buscar}?idEstadoOrden=4")).GetProperty("data").GetArrayLength() == 1,
            "Listado: la bandeja debe omitir completadas y permitir consultarlas con el filtro explícito.");
        // Una orden solicitada al final del día debe aparecer en ese mismo período.
        var fechaOriginal = orden.FechaSolicitud;
        orden.FechaSolicitud = new DateTime(2026, 11, 24, 23, 59, 59, DateTimeKind.Utc);
        const string periodo = "fechaDesde=2026-11-24&fechaHasta=2026-11-24";
        var filtradas = await Get(admin, path: $"{buscar}?idEstadoOrden=4&{periodo}");
        check(filtradas.GetProperty("totalRecords").GetInt32() == 1
            && filtradas.GetProperty("data").GetArrayLength() == 1, "Listado: debe incluir el último día del período.");
        foreach (var consulta in new[] { "idEstadoOrden=3&" + periodo, "fechaHasta=2026-11-23", "fechaDesde=2026-11-25" })
            check((await Get(admin, path: $"{buscar}?{consulta}")).GetProperty("totalRecords").GetInt32() == 0,
                $"Listado: el filtro {consulta} incluyó una orden fuera del estado o período.");
        check((await Get(ajeno, path: $"{buscar}?{periodo}")).GetProperty("totalRecords").GetInt32() == 0,
            "Listado: el filtro por período expuso una orden ajena.");
        check((await Get(admin, path: $"{buscar}?fechaHasta=9999-12-31")).GetProperty("totalRecords").GetInt32() == 1,
            "Listado: no admite la última fecha del calendario.");
        await Get(admin, 400, $"{buscar}?fechaHasta=2026-02-30");
        await Get(admin, 400, $"{buscar}?fechaDesde=2026-11-25&fechaHasta=2026-11-24");
        orden.FechaSolicitud = fechaOriginal;
        orden.CostoTotal = 1234m;
        check((await Get(admin)).GetProperty("data").GetProperty("costoTotal").GetDecimal() == 1234m, "Detalle: ignoró costo final persistido.");
        await Get(null, 401);
        var denied = await Get(ajeno, 403, "api/OrdenesMantenimiento/13?idUsuarioSolicitante=3");
        check(denied.GetProperty("data").ValueKind == JsonValueKind.Null, "Detalle: expuso una orden ajena.");
        await Get(tokens.CreateToken(5, "legado", "Legado", "Técnico").Token, 403);
        await Get(admin, 404, "api/OrdenesMantenimiento/99999");
        orden.OrdenTecnicos.Clear(); orden.RepuestosPendientesOrden.Clear(); orden.RepuestosUtilizados = null!;
        var empty = (await Get(admin)).GetProperty("data");
        check(empty.GetProperty("tecnicos").GetArrayLength() == 0 && empty.GetProperty("repuestosConsumidos").GetArrayLength() == 0
            && empty.GetProperty("repuestosPendientes").GetArrayLength() == 0 && empty.GetProperty("totalHoras").GetDecimal() == 0m,
            "Detalle: colecciones vacías o totales incorrectos.");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .AddInterceptors(new SuppressConnection(), new CaptureCommand(check)).Options;
        await using var context = new AppDbContext(options);
        try { await new OrdenMantenimientoRepository(context).GetByIdAsync(13); }
        catch (CapturedException) { }
        check(!context.ChangeTracker.Entries().Any(), "Detalle: consulta con tracking.");
    }
    private sealed class CapturedException : Exception { }
    private sealed class SuppressConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection, ConnectionEventData eventData,
            InterceptionResult result, CancellationToken cancellationToken = default) => ValueTask.FromResult(InterceptionResult.Suppress());
    }
    private sealed class CaptureCommand(Action<bool, string> check) : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,
            InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            check(command.CommandText.Contains("[Especialidad]") && command.CommandText.Contains("WHERE [o].[IdOrdenMantenimiento] = @")
                && command.Parameters.Cast<DbParameter>().Any(p => Equals(p.Value, 13)), "Detalle: SQL sin especialidad o sin filtro por orden.");
            throw new CapturedException();
        }
    }
}
