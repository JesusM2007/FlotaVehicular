using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

public static class TecnicosElegiblesChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var fixture = (FakeRepository)repository;
        var orden = (await repository.GetByIdAsync(13))!;
        const string path = "api/OrdenesMantenimiento/13/tecnicos-elegibles";
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;

        async Task<JsonElement> Get(string route, int status, string? token)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, route);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Elegibles: {route}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Elegibles: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Elegibles: falta traceId.");
            return body;
        }

        var originalEspecialidad = orden.TipoMantenimiento.IdEspecialidadRequerida;
        var originalEstado = orden.IdEstadoOrden;
        var originalCosto = orden.CostoTotal;
        var originalAsignaciones = orden.OrdenTecnicos.Count;
        try
        {
            fixture.TecnicosElegibles = [new TecnicoEspecialidad
            {
                IdTecnico = 7, IdEspecialidad = originalEspecialidad, NivelCertificacion = "Avanzado",
                Tecnico = new Tecnico { IdTecnico = 7, NombreCompleto = "Ana Técnica", TarifaHora = 4500.50m },
                Especialidad = new Especialidad { IdEspecialidad = originalEspecialidad, Nombre = "Mecánica Automotriz" }
            }];
            var body = await Get(path, 200, coordinador);
            var data = body.GetProperty("data");
            check(data.GetArrayLength() == 1, "Elegibles: se perdió el candidato.");
            var tecnico = data[0];
            check(tecnico.GetProperty("idTecnico").GetInt32() == 7
                && tecnico.GetProperty("nombreCompleto").GetString() == "Ana Técnica"
                && tecnico.GetProperty("idEspecialidad").GetInt32() == originalEspecialidad
                && tecnico.GetProperty("nombreEspecialidad").GetString() == "Mecánica Automotriz"
                && tecnico.GetProperty("nivelCertificacion").GetString() == "Avanzado"
                && tecnico.GetProperty("tarifaHora").GetDecimal() == 4500.50m, "Elegibles: mapeo incorrecto.");
            check(tecnico.EnumerateObject().Count() == 6, "Elegibles: expone campos ajenos al DTO.");
            await Get(path, 200, tokens.CreateToken(1, "admin", "Administrador", "Administrador").Token);
            var calls = FakeRepository.Calls;
            await Get(path, 401, null);
            await Get(path, 403, tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token);
            foreach (var id in new[] { 0, -1 })
                await Get($"api/OrdenesMantenimiento/{id}/tecnicos-elegibles", 400, coordinador);
            check(FakeRepository.Calls == calls, "Elegibles: acceso rechazado o ID inválido consultó el repositorio.");
            var missing = await Get("api/OrdenesMantenimiento/9999/tecnicos-elegibles", 404, coordinador);
            check(missing.GetProperty("codigo").GetString() == "NO_ENCONTRADO", "Elegibles: error de orden inexistente incorrecto.");
            check(FakeRepository.Calls == calls + 1, "Elegibles: consultó candidatos para una orden inexistente.");
            fixture.TecnicosElegibles = [];
            var empty = await Get(path, 200, coordinador);
            check(empty.GetProperty("data").GetArrayLength() == 0, "Elegibles: debe devolver [] sin candidatos.");
            orden.TipoMantenimiento.IdEspecialidadRequerida = 0;
            var invalid = await Get(path, 500, coordinador);
            check(invalid.GetProperty("codigo").GetString() == "ESPECIALIDAD_REQUERIDA_INVALIDA", "Elegibles: ocultó la configuración faltante.");
            check(orden.IdEstadoOrden == originalEstado && orden.CostoTotal == originalCosto
                && orden.OrdenTecnicos.Count == originalAsignaciones, "Elegibles: modificó la orden.");
        }
        finally
        {
            fixture.TecnicosElegibles = [];
            orden.TipoMantenimiento.IdEspecialidadRequerida = originalEspecialidad;
        }
    }
}
