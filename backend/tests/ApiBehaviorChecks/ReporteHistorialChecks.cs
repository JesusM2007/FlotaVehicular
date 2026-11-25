using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class ReporteHistorialChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var fixture = (FakeReporteRepository)services.GetRequiredService<IReporteRepository>();
        const string ruta = "api/Reportes/activos/1/historial";
        async Task<JsonElement> Get(string path, int expected, string? role = "Administrador", string? userQuery = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path + userQuery);
            if (role is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
                tokens.CreateToken(role == "Administrador" ? 1 : role == "Coordinador/Técnico" ? 2 : 3, "test", "Test", role).Token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == expected, $"Reporte B2: {path}: esperaba {expected}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == expected, "Reporte B2: status del contrato.");
            return expected == 200 ? body.GetProperty("data") : body;
        }
        void Orden(int id, int tipo, string nombre, string estado, DateTime fecha, int usuario = 3, int activo = 1)
        {
            fixture.Ordenes[id] = (tipo, usuario);
            fixture.Eventos.Add(new EventoHistorialActivoDto { TipoEvento = "OrdenMantenimiento", FechaEvento = fecha,
                IdActivo = activo, IdOrdenMantenimiento = id, CodigoOrden = $"ORD-{id}", TipoMantenimiento = nombre,
                EstadoOrden = estado, FechaSolicitud = fecha, FechaCierre = estado == EstadosOrden.Completada ? fecha.AddDays(20) : null });
        }
        void Resumen(JsonElement data, int ordenes, int completadas)
        {
            check(data.GetProperty("resumen").GetProperty("totalOrdenes").GetInt32() == ordenes
                && data.GetProperty("resumen").GetProperty("ordenesCompletadas").GetInt32() == completadas,
                "Reporte B2: totales del período incorrectos.");
        }
        try
        {
            fixture.Vehiculos[1] = new VehiculoHistorialDto { IdActivo = 1, Codigo = "VEH-1", Nombre = "Pickup",
                Categoria = "Livianos", EstadoActual = "Operativo", FechaAdquisicion = new DateTime(2020, 1, 1) };
            fixture.Vehiculos[2] = fixture.Vehiculos[1] with { IdActivo = 2, EstadoActual = "Dado de Baja" };
            fixture.Vehiculos[3] = fixture.Vehiculos[1] with { IdActivo = 3 };
            // Inserción desordenada para comprobar la ordenación del servicio y ambos límites del día.
            Orden(3, 2, "Correctivo", EstadosOrden.Solicitada, new DateTime(2026, 11, 25));
            Orden(2, 1, "Preventivo", EstadosOrden.Solicitada, new DateTime(2026, 11, 24, 23, 59, 59), 4);
            Orden(1, 1, "Preventivo", EstadosOrden.Completada, new DateTime(2026, 11, 24));
            Orden(4, 2, "Correctivo", EstadosOrden.Completada, new DateTime(2026, 11, 23));
            Orden(5, 1, "Preventivo", EstadosOrden.Solicitada, new DateTime(2026, 11, 24), 4, 3);
            fixture.Eventos.Add(new EventoHistorialActivoDto { TipoEvento = "CambioEstado", IdActivo = 1,
                IdHistorialEstadoActivo = 8, IdOrdenMantenimiento = 4, FechaEvento = new DateTime(2026, 11, 24, 12, 0, 0),
                EstadoAnterior = "En Mantenimiento", EstadoNuevo = "Operativo", IdUsuario = 2, Usuario = "Coordinador", Observacion = "Cierre" });
            fixture.Eventos.Add(new EventoHistorialActivoDto { TipoEvento = "CambioEstado", IdActivo = 1,
                IdHistorialEstadoActivo = 9, FechaEvento = new DateTime(2026, 11, 24, 13, 0, 0),
                EstadoAnterior = "Operativo", EstadoNuevo = "Fuera de Servicio", Usuario = "Administrador" });
            foreach (var role in new[] { "Administrador", "Coordinador/Técnico" })
            {
                var data = await Get(ruta, 200, role);
                Resumen(data, 4, 2);
                check(data.GetProperty("vehiculo").GetProperty("fechaRegistro").ValueKind == JsonValueKind.Null, "Reporte B2: fecha de registro inventada.");
                var eventos = data.GetProperty("lineaTiempo").EnumerateArray().ToArray();
                check(eventos.Length == 6 && eventos.Select(e => e.GetProperty("fechaEvento").GetDateTime())
                    .SequenceEqual(eventos.Select(e => e.GetProperty("fechaEvento").GetDateTime()).Order()), "Reporte B2: cronología.");
                check(eventos.Any(e => e.GetProperty("idHistorialEstadoActivo").ToString() == "8")
                    && eventos.Any(e => e.GetProperty("idOrdenMantenimiento").ToString() == "1"), "Reporte B2: identificadores de detalle.");
            }
            var periodo = await Get(ruta + "?fechaDesde=2026-11-24&fechaHasta=2026-11-24", 200);
            Resumen(periodo, 2, 1);
            var grupos = periodo.GetProperty("resumen").GetProperty("ordenesPorTipo");
            check(grupos.GetArrayLength() == 1 && grupos[0].GetProperty("totalOrdenes").GetInt32() == 2
                && grupos[0].GetProperty("ordenesCompletadas").GetInt32() == 1, "Reporte B2: agrupación por tipo.");
            check(periodo.GetProperty("lineaTiempo").GetArrayLength() == 4, "Reporte B2: filtro consistente en eventos.");
            Resumen(await Get(ruta + "?fechaDesde=2026-11-25", 200), 1, 0);
            Resumen(await Get(ruta + "?fechaHasta=2026-11-23", 200), 1, 1);
            Resumen(await Get(ruta + "?fechaHasta=9999-12-31", 200), 4, 2);
            var vacio = await Get("api/Reportes/activos/2/historial", 200);
            Resumen(vacio, 0, 0);
            check(vacio.GetProperty("lineaTiempo").GetArrayLength() == 0
                && vacio.GetProperty("resumen").GetProperty("ordenesPorTipo").GetArrayLength() == 0, "Reporte B2: colecciones vacías.");
            Resumen(await Get(ruta + "?fechaDesde=2027-01-01", 200, "Solicitante/Consulta"), 0, 0);
            var propio = await Get(ruta, 200, "Solicitante/Consulta", "?idUsuarioSolicitante=4");
            Resumen(propio, 3, 2);
            check(propio.GetProperty("lineaTiempo").GetArrayLength() == 4, "Reporte B2: expuso órdenes/cambios ajenos.");
            await Get("api/Reportes/activos/3/historial", 403, "Solicitante/Consulta");
            await Get("api/Reportes/activos/2/historial", 403, "Solicitante/Consulta");
            await Get("api/Reportes/activos/999/historial", 404);
            await Get(ruta, 401, null);
            foreach (var path in new[] { "api/Reportes/activos/0/historial", "api/Reportes/activos/-1/historial",
                "api/Reportes/activos/invalido/historial", "api/Reportes/activos/2147483648/historial",
                ruta + "?fechaDesde=incorrecta", ruta + "?fechaHasta=2026-02-30",
                ruta + "?fechaDesde=2026-12-01&fechaHasta=2026-11-01" })
            {
                var calls = fixture.Calls;
                await Get(path, 400);
                check(fixture.Calls == calls, "Reporte B2: consultó datos con filtros inválidos.");
            }
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IReporteService>();
            check((await service.GetHistorialActivoAsync(0, null, null, null)).Status == 400, "Reporte B2: validación en Application.");
        }
        finally { fixture.Vehiculos.Clear(); fixture.Ordenes.Clear(); fixture.Eventos.Clear(); }
    }
}
