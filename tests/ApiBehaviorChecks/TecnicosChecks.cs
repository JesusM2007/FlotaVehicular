using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;

public static class TecnicosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakePersonalData fixture, Action<bool, string> check)
    {
        fixture.Tecnicos.Clear();
        fixture.Especialidades.Clear();
        fixture.Relaciones.Clear();
        fixture.TecnicosConOrdenes.Clear();
        async Task<JsonElement> Send(HttpMethod method, string path, object? payload, int status)
        {
            using var request = new HttpRequestMessage(method, path);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"{method} {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Técnicos: status inconsistente");
            check(!string.IsNullOrEmpty(body.GetProperty("traceId").GetString()), "Técnicos: falta traceId");
            if (status == 201)
            {
                check(response.Headers.Location is not null, "Creación sin Location");
                using var read = await client.GetAsync(response.Headers.Location);
                check(read.IsSuccessStatusCode, "Location no permite consultar el recurso");
            }
            return body;
        }

        await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = " " }, 400);
        var specialty = (await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = " Mecánica ", Descripcion = "Motores" }, 201)).GetProperty("data");
        var eid = specialty.GetProperty("idEspecialidad").GetInt32();
        check(specialty.GetProperty("nombre").GetString() == "Mecánica", "No se normalizó el nombre");
        await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = "mecánica", Descripcion = "Duplicado" }, 409);
        var second = (await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = "Electricidad", Descripcion = "Tableros" }, 201)).GetProperty("data").GetProperty("idEspecialidad").GetInt32();
        await Send(HttpMethod.Put, $"api/Especialidades/{second}", new { Nombre = "Mecánica", Descripcion = "Duplicado" }, 409);
        await Send(HttpMethod.Put, "api/Especialidades/999", new { Nombre = "Ausente", Descripcion = "No existe" }, 404);

        var input = new TecnicoCreateDto { Identificacion = " TEC-001 ", NombreCompleto = "Ana Pérez", Telefono = "8888-9999", Correo = "ana@example.com", Disponible = true, TarifaHora = 125.50m };
        foreach (var invalid in new[] { input with { Correo = "incorrecto" }, input with { TarifaHora = -1 }, input with { Identificacion = " " }, input with { NombreCompleto = new string('a', 151) } })
            await Send(HttpMethod.Post, "api/Tecnicos", invalid, 400);
        var tecnico = (await Send(HttpMethod.Post, "api/Tecnicos", input, 201)).GetProperty("data");
        var tid = tecnico.GetProperty("idTecnico").GetInt32();
        var path = $"api/Tecnicos/{tid}";
        check(tecnico.GetProperty("activo").GetBoolean() && tecnico.GetProperty("cantidadEspecialidades").GetInt32() == 0, "Estado inicial o conteo incorrectos");
        check(tecnico.GetProperty("identificacion").GetString() == "TEC-001", "Identificación sin normalizar");
        await Send(HttpMethod.Post, "api/Tecnicos", input, 409);
        var otherId = (await Send(HttpMethod.Post, "api/Tecnicos", input with { Identificacion = "TEC-002", Disponible = false }, 201))
            .GetProperty("data").GetProperty("idTecnico").GetInt32();
        var edit = new TecnicoUpdateDto { Identificacion = "TEC-001", NombreCompleto = "Ana actualizada", Telefono = "8888-7777", Correo = "ana@example.com", Disponible = false, TarifaHora = 150.25m };
        await Send(HttpMethod.Put, "api/Tecnicos/999", edit, 404);
        await Send(HttpMethod.Put, $"api/Tecnicos/{otherId}", edit, 409);

        var relation = new TecnicoEspecialidadCreateDto { IdEspecialidad = eid, NivelCertificacion = " Avanzado ", FechaObtencion = DateTime.Today.AddYears(-3).AddDays(1) };
        foreach (var invalid in new[] { relation with { IdEspecialidad = 0 }, relation with { NivelCertificacion = " " }, relation with { FechaObtencion = null }, relation with { FechaObtencion = DateTime.Today.AddDays(1) } })
            await Send(HttpMethod.Post, path + "/especialidades", invalid, 400);
        await Send(HttpMethod.Post, "api/Tecnicos/999/especialidades", relation, 404);
        await Send(HttpMethod.Post, path + "/especialidades", relation with { IdEspecialidad = 999 }, 404);
        var linked = (await Send(HttpMethod.Post, path + "/especialidades", relation, 201)).GetProperty("data");
        check(linked.GetProperty("cantidadEspecialidades").GetInt32() == 1, "Conteo de especialidades incorrecto");
        var certification = linked.GetProperty("especialidades")[0];
        check(certification.GetProperty("nivelCertificacion").GetString() == "Avanzado" && certification.GetProperty("antiguedadAnios").GetInt32() == 2, "Certificación o antigüedad incorrectas");
        await Send(HttpMethod.Post, path + "/especialidades", relation, 409);
        await Send(HttpMethod.Post, path + "/especialidades", relation with { IdEspecialidad = second }, 201);
        await Send(HttpMethod.Post, $"api/Tecnicos/{otherId}/especialidades", relation, 201);

        var list = (await Send(HttpMethod.Get, $"api/Tecnicos?idEspecialidad={eid}&disponible=true", null, 200)).GetProperty("data");
        check(list.GetArrayLength() == 1 && list[0].GetProperty("idTecnico").GetInt32() == tid && list[0].GetProperty("cantidadEspecialidades").GetInt32() == 2, "Filtros combinados o conteo incorrectos");
        list = (await Send(HttpMethod.Get, $"api/Tecnicos?idEspecialidad={eid}&disponible=false", null, 200)).GetProperty("data");
        check(list.GetArrayLength() == 1 && list[0].GetProperty("idTecnico").GetInt32() == otherId, "Filtro disponible=false ignorado");
        check((await Send(HttpMethod.Get, "api/Tecnicos?idEspecialidad=999", null, 200)).GetProperty("data").GetArrayLength() == 0, "Filtro sin coincidencias debe devolver []");
        await Send(HttpMethod.Get, "api/Tecnicos?idEspecialidad=0", null, 400);
        await Send(HttpMethod.Get, "api/Tecnicos?disponible=incorrecto", null, 400);

        var updated = (await Send(HttpMethod.Put, path, edit, 200)).GetProperty("data");
        check(updated.GetProperty("nombreCompleto").GetString() == edit.NombreCompleto && updated.GetProperty("tarifaHora").GetDecimal() == edit.TarifaHora
            && updated.GetProperty("cantidadEspecialidades").GetInt32() == 2, "La edición del record no guardó datos o perdió relaciones");
        var detail = (await Send(HttpMethod.Get, $"api/Especialidades/{eid}", null, 200)).GetProperty("data");
        var owner = detail.GetProperty("tecnicos").EnumerateArray().Single(t => t.GetProperty("idTecnico").GetInt32() == tid);
        check(owner.GetProperty("nombreCompleto").GetString() == edit.NombreCompleto && !owner.GetProperty("disponible").GetBoolean()
            && owner.GetProperty("nivelCertificacion").GetString() == "Avanzado", "Detalle inverso de especialidad incompleto");
        detail = (await Send(HttpMethod.Put, $"api/Especialidades/{eid}", new { Nombre = "Mecánica industrial", Descripcion = "Actualizada" }, 200)).GetProperty("data");
        check(detail.GetProperty("tecnicos").GetArrayLength() == 2 && detail.GetProperty("descripcion").GetString() == "Actualizada", "Editar especialidad perdió las asociaciones");
        linked = (await Send(HttpMethod.Get, path, null, 200)).GetProperty("data");
        check(linked.GetProperty("especialidades").EnumerateArray().Any(e => e.GetProperty("nombreEspecialidad").GetString() == "Mecánica industrial"), "El detalle del técnico no refleja la edición de especialidad");

        await Send(HttpMethod.Delete, path + $"/especialidades/{eid}", null, 200);
        await Send(HttpMethod.Delete, path + $"/especialidades/{eid}", null, 404);
        await Send(HttpMethod.Delete, path + $"/especialidades/{second}", null, 200);
        linked = (await Send(HttpMethod.Get, path, null, 200)).GetProperty("data");
        check(linked.GetProperty("cantidadEspecialidades").GetInt32() == 0 && linked.GetProperty("especialidades").GetArrayLength() == 0, "Desasociación no se reflejó en el detalle");
        detail = (await Send(HttpMethod.Get, $"api/Especialidades/{eid}", null, 200)).GetProperty("data");
        check(detail.GetProperty("tecnicos").GetArrayLength() == 1, "Desasociar eliminó relaciones de otro técnico");
        await Send(HttpMethod.Delete, path, null, 200);
        await Send(HttpMethod.Delete, $"api/Especialidades/{eid}", null, 409);
        await Send(HttpMethod.Delete, $"api/Especialidades/{second}", null, 200);
        await Send(HttpMethod.Delete, $"api/Especialidades/{second}", null, 404);
        await Send(HttpMethod.Delete, "api/Especialidades/0", null, 400);

        using var scope = services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ITecnicoService>();
        var invalidDirect = await service.AsociarEspecialidadAsync(tid, relation with { FechaObtencion = DateTime.Today.AddDays(1) });
        check(invalidDirect.Status == 400, "El servicio directo omitió la validación de fecha");
        check((await service.SearchAsync(new TecnicoSearchDto { IdEspecialidad = -1 })).Status == 400, "El servicio directo omitió validar filtros");
    }
}
