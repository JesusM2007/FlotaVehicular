using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class CostosTecnicosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var fixture = (FakeRepository)repository;
        var orden = (await repository.GetByIdAsync(13))!;
        var propietario = orden.IdUsuarioSolicitante;
        var tipo = orden.TipoMantenimiento;
        var estado = orden.EstadoOrden;
        var costo = orden.CostoTotal;
        const string path = "api/OrdenesMantenimiento/13/tecnicos";
        var admin = tokens.CreateToken(1, "admin", "Administrador", "Administrador").Token;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        var solicitante = tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token;
        var otro = tokens.CreateToken(4, "otro", "Otro solicitante", "Solicitante/Consulta").Token;

        async Task<JsonElement> Get(string route, int status, string? token)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, route);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Costos: {route}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Costos: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Costos: falta traceId.");
            if (status >= 400) check(!body.TryGetProperty("data", out var data) || data.ValueKind == JsonValueKind.Null,
                "Costos: una respuesta rechazada expone asignaciones.");
            return body;
        }

        try
        {
            orden.IdUsuarioSolicitante = 3;
            orden.TipoMantenimiento = new TipoMantenimiento { Nombre = "Mantenimiento de prueba", IdEspecialidadRequerida = 5,
                EspecialidadRequerida = new Especialidad { IdEspecialidad = 5, Nombre = "Especialidad requerida" } };
            var fecha = DateTime.UtcNow.AddDays(-2);
            var tecnico = new Tecnico { IdTecnico = 7, NombreCompleto = "Ana", Activo = false, Disponible = false, TarifaHora = 9000m,
                TecnicoEspecialidades = [new TecnicoEspecialidad { IdEspecialidad = 8, Especialidad = new Especialidad { Nombre = "Otra especialidad" } }] };
            fixture.Asignaciones.AddRange([
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 7, OrdenMantenimiento = orden, Tecnico = tecnico,
                    FechaAsignacion = fecha, HorasTrabajadas = 1.25m, TarifaHoraAplicada = 4500.50m },
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 8, OrdenMantenimiento = orden,
                    Tecnico = new Tecnico { IdTecnico = 8, NombreCompleto = "Bruno", TarifaHora = 9999 },
                    FechaAsignacion = fecha, HorasTrabajadas = 2.50m, TarifaHoraAplicada = 3200m },
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 9, OrdenMantenimiento = orden,
                    Tecnico = new Tecnico { IdTecnico = 9, NombreCompleto = "Carla" },
                    FechaAsignacion = fecha, HorasTrabajadas = 0m, TarifaHoraAplicada = 2000m },
                new OrdenTecnico { IdOrdenMantenimiento = 14, IdTecnico = 7, OrdenMantenimiento = orden, Tecnico = tecnico,
                    HorasTrabajadas = 100m, TarifaHoraAplicada = 9000m }]);

            foreach (var token in new[] { admin, coordinador, solicitante })
            {
                var data = (await Get(path, 200, token)).GetProperty("data");
                check(data.GetProperty("idOrdenMantenimiento").GetInt32() == 13
                    && data.GetProperty("cantidadTecnicos").GetInt32() == 3, "Costos: cantidad o ID de orden incorrectos.");
                check(data.GetProperty("totalHoras").GetDecimal() == 3.75m
                    && data.GetProperty("totalManoObra").GetDecimal() == 13625.625m, "Costos: totales incorrectos.");
                var tecnicos = data.GetProperty("tecnicos");
                check(tecnicos.GetArrayLength() == 3 && tecnicos[0].GetProperty("idTecnico").GetInt32() == 7
                    && tecnicos[0].GetProperty("nombreCompleto").GetString() == "Ana", "Costos: faltan asignados o están duplicados.");
                check(tecnicos[0].GetProperty("idEspecialidad").GetInt32() == 5
                    && tecnicos[0].GetProperty("nombreEspecialidad").GetString() == "Especialidad requerida",
                    "Costos: no usa la especialidad con la que participa.");
                check(tecnicos[0].GetProperty("fechaAsignacion").GetDateTime() == fecha
                    && tecnicos[0].GetProperty("tarifaHoraAplicada").GetDecimal() == 4500.50m
                    && tecnicos[0].GetProperty("horasTrabajadas").GetDecimal() == 1.25m,
                    "Costos: no conserva los datos históricos.");
                check(tecnicos.EnumerateArray().Select(t => t.GetProperty("costoManoObra").GetDecimal())
                    .SequenceEqual(new[] { 5625.625m, 8000m, 0m }), "Costos: fórmula por técnico incorrecta.");
            }
            tecnico.TarifaHora = 99999m;
            orden.EstadoOrden = new EstadoOrden { Nombre = EstadosOrden.Completada };
            var historico = (await Get(path, 200, solicitante)).GetProperty("data");
            check(historico.GetProperty("totalManoObra").GetDecimal() == 13625.625m,
                "Costos: cambiar la tarifa actual alteró el costo histórico.");
            var calls = FakeRepository.Calls;
            await Get(path, 401, null);
            await Get("api/OrdenesMantenimiento/0/tecnicos", 400, admin);
            check(FakeRepository.Calls == calls, "Costos: una petición inválida accedió al repositorio.");
            var forbidden = await Get(path + "?idUsuarioSolicitante=3", 403, otro);
            check(forbidden.GetProperty("codigo").GetString() == "ACCESO_DENEGADO" && FakeRepository.Calls == calls + 1,
                "Costos: el solicitante ajeno llegó a consultar asignaciones o falsificó el propietario.");
            await Get("api/OrdenesMantenimiento/999999/tecnicos", 404, solicitante);
            check(FakeRepository.Calls == calls + 2, "Costos: consultó asignaciones de una orden inexistente.");
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.GetTecnicosAsignadosAsync(13, 4)).Status == 403, "Costos: Application no valida el propietario.");
            check(orden.CostoTotal == costo && fixture.Asignaciones[0].HorasTrabajadas == 1.25m
                && fixture.Asignaciones[0].TarifaHoraAplicada == 4500.50m, "Costos: la consulta persistió cambios.");
            fixture.Asignaciones.Clear();
            var vacio = (await Get(path, 200, solicitante)).GetProperty("data");
            check(vacio.GetProperty("tecnicos").GetArrayLength() == 0 && vacio.GetProperty("cantidadTecnicos").GetInt32() == 0
                && vacio.GetProperty("totalHoras").GetDecimal() == 0 && vacio.GetProperty("totalManoObra").GetDecimal() == 0,
                "Costos: una orden sin asignaciones debe devolver lista vacía y totales cero.");
        }
        finally
        {
            fixture.Asignaciones.Clear();
            orden.IdUsuarioSolicitante = propietario;
            orden.TipoMantenimiento = tipo;
            orden.EstadoOrden = estado;
        }
    }
}
