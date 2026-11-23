using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class HorasTecnicosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var fixture = (FakeRepository)repository;
        var orden = (await repository.GetByIdAsync(13))!;
        var estado = orden.EstadoOrden;
        var idEstado = orden.IdEstadoOrden;
        var costo = orden.CostoTotal;
        var fecha = DateTime.UtcNow.AddDays(-1);
        var asignacion = new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 7,
            FechaAsignacion = fecha, TarifaHoraAplicada = 4500.50m };
        fixture.Asignaciones.AddRange([asignacion,
            new OrdenTecnico { IdOrdenMantenimiento = 14, IdTecnico = 7, HorasTrabajadas = 5 },
            new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 8, HorasTrabajadas = 6 },
            new OrdenTecnico { IdOrdenMantenimiento = 14, IdTecnico = 9, HorasTrabajadas = 7 }]);
        const string path = "api/OrdenesMantenimiento/13/tecnicos/7/horas";
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;

        async Task<JsonElement> Post(string route, object? payload, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, route) { Content = JsonContent.Create(payload) };
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Horas: {route}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Horas: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Horas: falta traceId.");
            if (codigo is not null) check(body.GetProperty("codigo").GetString() == codigo, "Horas: código incorrecto.");
            return body;
        }

        try
        {
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = 87, Nombre = "En Ejecución" };
            orden.IdEstadoOrden = 87;
            var calls = FakeRepository.Calls;
            await Post(path, new { Horas = 1 }, 401, null, "AUTENTICACION_REQUERIDA");
            foreach (var rol in new[] { "Administrador", "Solicitante/Consulta" })
                await Post(path, new { Horas = 1 }, 403, tokens.CreateToken(3, "usuario", "Usuario", rol).Token, "ACCESO_DENEGADO");
            foreach (var payload in new object?[] { null, new { }, new { Horas = "texto" },
                new { Horas = 0 }, new { Horas = -1 }, new { Horas = 24.01m }, new { Horas = 0.001m } })
                await Post(path, payload, 400, coordinador);
            foreach (var route in new[] { "api/OrdenesMantenimiento/0/tecnicos/7/horas", "api/OrdenesMantenimiento/13/tecnicos/-1/horas" })
                await Post(route, new { Horas = 1 }, 400, coordinador);
            check(FakeRepository.Calls == calls, "Horas: autorización o formato inválido alcanzó el repositorio.");
            await Post("api/OrdenesMantenimiento/999999/tecnicos/7/horas", new { Horas = 1 }, 404, coordinador, "NO_ENCONTRADO");
            foreach (var id in new[] { 9, 999 })
                await Post($"api/OrdenesMantenimiento/13/tecnicos/{id}/horas", new { Horas = 1 }, 404, coordinador, "TECNICO_NO_ASIGNADO");
            foreach (var nombre in new[] { EstadosOrden.Solicitada, EstadosOrden.Diagnosticada, EstadosOrden.Completada })
            {
                orden.EstadoOrden.Nombre = nombre;
                await Post(path, new { Horas = 1 }, 409, coordinador, "ESTADO_ORDEN_INVALIDO");
                check(orden.EstadoOrden.Nombre == nombre, "Horas: cambió automáticamente el estado.");
            }
            orden.EstadoOrden.Nombre = "En Ejecución";
            fixture.ConflictoHoras = true;
            await Post(path, new { Horas = 1 }, 409, coordinador, "CONFLICTO");
            fixture.ConflictoHoras = false;
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            foreach (var horas in new[] { -1m, 0m, 24.01m, 0.001m })
                check((await service.RegistrarHorasAsync(13, 7, new OrdenTecnicoHorasDto { Horas = horas })).Status == 400,
                    "Horas: Application aceptó horas inválidas.");
            check((await service.RegistrarHorasAsync(0, 7, new OrdenTecnicoHorasDto { Horas = 1 })).Status == 400
                && (await service.RegistrarHorasAsync(13, 0, new OrdenTecnicoHorasDto { Horas = 1 })).Status == 400,
                "Horas: Application aceptó identificadores inválidos.");
            check(asignacion.HorasTrabajadas == 0, "Horas: una solicitud rechazada modificó el acumulado.");

            decimal total = 0;
            foreach (var horas in new[] { 1.50m, 2.25m, 24m, 0.01m })
            {
                var result = await Post(path, new { Horas = horas, HorasTrabajadas = 999, TarifaHoraAplicada = 1,
                    FechaAsignacion = "2000-01-01", IdTecnico = 8, IdOrdenMantenimiento = 14 }, 200, coordinador);
                total += horas;
                var data = result.GetProperty("data");
                check(data.GetProperty("horasTrabajadas").GetDecimal() == total && asignacion.HorasTrabajadas == total,
                    "Horas: no acumuló correctamente o limitó el total a 24.");
                check(data.GetProperty("idOrdenMantenimiento").GetInt32() == 13 && data.GetProperty("idTecnico").GetInt32() == 7,
                    "Horas: modificó otra asignación.");
                check(data.GetProperty("tarifaHoraAplicada").GetDecimal() == 4500.50m
                    && data.GetProperty("fechaAsignacion").GetDateTime() == fecha,
                    "Horas: modificó tarifa o fecha de asignación.");
            }
            check(asignacion.TarifaHoraAplicada == 4500.50m && asignacion.FechaAsignacion == fecha,
                "Horas: sobrescribió los datos históricos.");
            check(fixture.Asignaciones.Skip(1).Select(a => a.HorasTrabajadas).SequenceEqual(new[] { 5m, 6m, 7m }),
                "Horas: modificó horas de otra orden o técnico.");
            check(orden.IdEstadoOrden == 87 && orden.EstadoOrden.Nombre == "En Ejecución" && orden.CostoTotal == costo,
                "Horas: modificó el estado o costo de la orden.");
        }
        finally
        {
            fixture.Asignaciones.Clear();
            fixture.ConflictoHoras = false;
            orden.EstadoOrden = estado;
            orden.IdEstadoOrden = idEstado;
        }
    }
}
