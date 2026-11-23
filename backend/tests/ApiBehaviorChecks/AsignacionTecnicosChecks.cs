using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class AsignacionTecnicosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakePersonalData personal,
        IJwtTokenService tokens, Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var fixture = (FakeRepository)repository;
        var orden = (await repository.GetByIdAsync(13))!;
        var estado = orden.EstadoOrden;
        var idEstado = orden.IdEstadoOrden;
        var especialidad = orden.TipoMantenimiento.IdEspecialidadRequerida;
        var costo = orden.CostoTotal;
        var idTecnico = personal.Tecnicos.Keys.DefaultIfEmpty().Max() + 1;
        var idEspecialidad = personal.Especialidades.Keys.DefaultIfEmpty().Max() + 1;
        var tecnico = new Tecnico { IdTecnico = idTecnico, NombreCompleto = "Técnico de asignación",
            Activo = true, Disponible = true, TarifaHora = 4500.50m };
        personal.Tecnicos.Add(idTecnico, tecnico);
        personal.Especialidades.Add(idEspecialidad, new Especialidad { IdEspecialidad = idEspecialidad, Nombre = "Especialidad de asignación" });
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        const string path = "api/OrdenesMantenimiento/13/tecnicos";

        async Task<JsonElement> Post(string route, object? payload, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, route);
            request.Content = JsonContent.Create(payload);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Asignación: {route}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Asignación: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Asignación: falta traceId.");
            if (codigo is not null) check(body.GetProperty("codigo").GetString() == codigo, "Asignación: código incorrecto.");
            return body;
        }

        try
        {
            var payload = new { IdTecnico = idTecnico };
            await Post(path, payload, 401, null, "AUTENTICACION_REQUERIDA");
            foreach (var rol in new[] { "Administrador", "Solicitante/Consulta" })
                await Post(path, payload, 403, tokens.CreateToken(3, "usuario", "Usuario", rol).Token, "ACCESO_DENEGADO");
            foreach (var invalid in new object?[] { null, new { }, new { IdTecnico = 0 }, new { IdTecnico = -1 }, new { IdTecnico = "texto" } })
                await Post(path, invalid, 400, coordinador);
            await Post("api/OrdenesMantenimiento/0/tecnicos", payload, 400, coordinador);
            await Post("api/OrdenesMantenimiento/999999/tecnicos", payload, 404, coordinador, "NO_ENCONTRADO");
            await Post(path, new { IdTecnico = idTecnico + 100 }, 404, coordinador, "NO_ENCONTRADO");
            foreach (var nombre in new[] { EstadosOrden.Solicitada, EstadosOrden.Diagnosticada, EstadosOrden.Completada })
            {
                orden.EstadoOrden = new EstadoOrden { Nombre = nombre };
                await Post(path, payload, 409, coordinador, "ESTADO_ORDEN_INVALIDO");
                check(orden.EstadoOrden.Nombre == nombre, "Asignación: cambió automáticamente el estado.");
            }
            // Un ID distinto prueba que la validación usa el nombre del catálogo.
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = 87, Nombre = "En Ejecución" };
            orden.IdEstadoOrden = 87;
            orden.TipoMantenimiento.IdEspecialidadRequerida = idEspecialidad;
            tecnico.Activo = false;
            await Post(path, payload, 409, coordinador, "TECNICO_NO_DISPONIBLE");
            tecnico.Activo = true;
            tecnico.Disponible = false;
            await Post(path, payload, 409, coordinador, "TECNICO_NO_DISPONIBLE");
            tecnico.Disponible = true;
            await Post(path, payload, 409, coordinador, "ESPECIALIDAD_INCOMPATIBLE");
            personal.Relaciones.Add(new TecnicoEspecialidad { IdTecnico = idTecnico, IdEspecialidad = idEspecialidad });
            orden.TipoMantenimiento.IdEspecialidadRequerida = 0;
            await Post(path, payload, 500, coordinador, "ESPECIALIDAD_REQUERIDA_INVALIDA");
            orden.TipoMantenimiento.IdEspecialidadRequerida = idEspecialidad;

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.AsignarTecnicoAsync(0, new OrdenTecnicoCreateDto { IdTecnico = idTecnico })).Status == 400,
                "Asignación: Application aceptó una orden inválida.");
            check((await service.AsignarTecnicoAsync(13, new OrdenTecnicoCreateDto())).Status == 400,
                "Asignación: Application aceptó un técnico inválido.");
            check(fixture.Asignaciones.Count == 0, "Asignación: una solicitud rechazada escribió datos.");
            fixture.ConflictoAsignacion = true;
            await Post(path, payload, 409, coordinador, "CONFLICTO");
            fixture.ConflictoAsignacion = false;
            fixture.TecnicosElegibles = [new TecnicoEspecialidad { IdTecnico = idTecnico, IdEspecialidad = idEspecialidad,
                Tecnico = tecnico, Especialidad = personal.Especialidades[idEspecialidad] }];
            var inicio = DateTime.UtcNow;
            var created = await Post(path, new { IdTecnico = idTecnico, IdOrdenMantenimiento = 999,
                FechaAsignacion = "2000-01-01", HorasTrabajadas = 99, TarifaHoraAplicada = 1 }, 201, coordinador);
            var data = created.GetProperty("data");
            var asignacion = fixture.Asignaciones.Single();
            check(data.GetProperty("idOrdenMantenimiento").GetInt32() == 13 && data.GetProperty("idTecnico").GetInt32() == idTecnico,
                "Asignación: IDs incorrectos.");
            check(data.GetProperty("horasTrabajadas").GetDecimal() == 0 && asignacion.HorasTrabajadas == 0,
                "Asignación: no inicializó las horas en cero.");
            check(data.GetProperty("tarifaHoraAplicada").GetDecimal() == 4500.50m && asignacion.TarifaHoraAplicada == 4500.50m,
                "Asignación: no conservó la tarifa del técnico.");
            var fecha = data.GetProperty("fechaAsignacion").GetDateTime();
            check(fecha == asignacion.FechaAsignacion && fecha.Kind == DateTimeKind.Utc && fecha >= inicio && fecha <= DateTime.UtcNow,
                "Asignación: fecha no generada por el servidor en UTC.");
            tecnico.TarifaHora = 9000m;
            await Post(path, payload, 409, coordinador, "TECNICO_DUPLICADO");
            check(fixture.Asignaciones.Count == 1 && asignacion.TarifaHoraAplicada == 4500.50m,
                "Asignación: duplicó o sobrescribió la tarifa histórica.");
            using var get = new HttpRequestMessage(HttpMethod.Get, path.Replace("/tecnicos", "/tecnicos-elegibles"));
            get.Headers.Authorization = new AuthenticationHeaderValue("Bearer", coordinador);
            using var response = await client.SendAsync(get);
            var elegibles = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
            check(response.IsSuccessStatusCode && elegibles.GetProperty("data").GetArrayLength() == 0,
                "Asignación: el técnico sigue apareciendo como elegible.");
            check(orden.IdEstadoOrden == 87 && orden.EstadoOrden.Nombre == "En Ejecución" && orden.CostoTotal == costo
                && tecnico.Activo && tecnico.Disponible, "Asignación: modificó estado, costo o disponibilidad.");
        }
        finally
        {
            fixture.Asignaciones.Clear();
            fixture.ConflictoAsignacion = false;
            fixture.TecnicosElegibles = [];
            personal.Relaciones.RemoveAll(te => te.IdTecnico == idTecnico);
            personal.Tecnicos.Remove(idTecnico);
            personal.Especialidades.Remove(idEspecialidad);
            orden.EstadoOrden = estado;
            orden.IdEstadoOrden = idEstado;
            orden.TipoMantenimiento.IdEspecialidadRequerida = especialidad;
        }
    }
}
