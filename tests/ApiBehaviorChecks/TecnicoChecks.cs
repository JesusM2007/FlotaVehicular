using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;

public static class TecnicoChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakePersonalData fixture, Action<bool, string> check)
    {
        async Task<JsonElement> Send(HttpMethod method, string path, object? payload, int status)
        {
            using var request = new HttpRequestMessage(method, path);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"{method} {path}: esperaba {status}; recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Personal: código HTTP y cuerpo inconsistentes.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Personal: falta traceId.");
            if (status == 400) check(body.GetProperty("errores").EnumerateObject().Any(), "Personal: faltan errores por campo.");
            if (status == 201)
            {
                check(response.Headers.Location is not null, "Personal: creación sin Location.");
                using var read = await client.GetAsync(response.Headers.Location);
                check(read.IsSuccessStatusCode, "Personal: Location no permite recuperar el recurso creado.");
            }
            return body;
        }

        // Registrar especialidades valida sus datos y el nombre único, también desde Application.
        await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = "  ", Descripcion = "Descripción" }, 400);
        var especialidad = await Send(HttpMethod.Post, "api/Especialidades", new EspecialidadCreateDto { Nombre = " Electricidad ", Descripcion = "Diagnóstico eléctrico" }, 201);
        var especialidadId = especialidad.GetProperty("data").GetProperty("idEspecialidad").GetInt32();
        check(especialidad.GetProperty("data").GetProperty("nombre").GetString() == "Electricidad", "Especialidad: no normalizó el nombre.");
        await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = "Electricidad", Descripcion = "Duplicada" }, 409);
        await Send(HttpMethod.Put, "api/Especialidades/999", new { Nombre = "Hidráulica", Descripcion = "Circuitos hidráulicos" }, 404);
        await Send(HttpMethod.Put, $"api/Especialidades/{especialidadId}", new { Nombre = "Electricidad", Descripcion = "" }, 400);
        var otra = await Send(HttpMethod.Post, "api/Especialidades", new { Nombre = "Hidráulica", Descripcion = "Circuitos hidráulicos" }, 201);
        var otraId = otra.GetProperty("data").GetProperty("idEspecialidad").GetInt32();
        await Send(HttpMethod.Put, $"api/Especialidades/{otraId}", new { Nombre = "Electricidad", Descripcion = "Duplicada" }, 409);

        var input = new TecnicoCreateDto { Identificacion = " TEC-001 ", NombreCompleto = " Ana Técnica ",
            Telefono = "8811-2233", Correo = "ana@example.com", Disponible = true, TarifaHora = 4500, Activo = true };
        await Send(HttpMethod.Post, "api/Tecnicos", input with { TarifaHora = -1 }, 400);
        await Send(HttpMethod.Post, "api/Tecnicos", input with { Correo = "correo-invalido" }, 400);
        await Send(HttpMethod.Post, "api/Tecnicos", input with { Identificacion = "  " }, 400);
        var created = await Send(HttpMethod.Post, "api/Tecnicos", input, 201);
        var id = created.GetProperty("data").GetProperty("idTecnico").GetInt32();
        check(created.GetProperty("data").GetProperty("identificacion").GetString() == "TEC-001", "Técnico: no normalizó identificación.");
        check(created.GetProperty("data").GetProperty("especialidades").GetArrayLength() == 0, "Técnico nuevo con especialidades inesperadas.");
        await Send(HttpMethod.Post, "api/Tecnicos", input, 409);
        await Send(HttpMethod.Put, "api/Tecnicos/999", input, 404);
        await Send(HttpMethod.Put, $"api/Tecnicos/{id}", input with { NombreCompleto = " " }, 400);
        var second = await Send(HttpMethod.Post, "api/Tecnicos", input with { Identificacion = "TEC-002", Disponible = false }, 201);
        var secondId = second.GetProperty("data").GetProperty("idTecnico").GetInt32();
        await Send(HttpMethod.Put, $"api/Tecnicos/{secondId}", input, 409);
        var third = await Send(HttpMethod.Post, "api/Tecnicos", input with { Identificacion = "TEC-003", Activo = false }, 201);
        var thirdId = third.GetProperty("data").GetProperty("idTecnico").GetInt32();

        var relation = new TecnicoEspecialidadCreateDto { IdEspecialidad = especialidadId, NivelCertificacion = " Avanzado ", FechaObtencion = new DateTime(2020, 3, 12) };
        var associationPath = $"api/Tecnicos/{id}/especialidades";
        await Send(HttpMethod.Post, associationPath, relation with { NivelCertificacion = " " }, 400);
        await Send(HttpMethod.Post, associationPath, relation with { FechaObtencion = null }, 400);
        await Send(HttpMethod.Post, associationPath, relation with { FechaObtencion = new DateTime(9999, 12, 31) }, 400);
        await Send(HttpMethod.Post, associationPath, relation with { IdEspecialidad = 999 }, 404);
        await Send(HttpMethod.Post, "api/Tecnicos/999/especialidades", relation, 404);
        await Send(HttpMethod.Post, associationPath, relation, 201);
        var writesBeforeDuplicate = fixture.Writes;
        await Send(HttpMethod.Post, associationPath, relation, 409);
        check(fixture.Writes == writesBeforeDuplicate, "Asociación duplicada produjo una escritura.");

        var detail = await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 200);
        var nested = detail.GetProperty("data").GetProperty("especialidades")[0];
        check(nested.GetProperty("nombreEspecialidad").GetString() == "Electricidad", "Detalle: no resolvió la especialidad.");
        check(nested.GetProperty("nivelCertificacion").GetString() == "Avanzado", "Detalle: perdió el nivel de certificación.");
        check(nested.GetProperty("fechaObtencion").GetDateTime() == new DateTime(2020, 3, 12), "Detalle: perdió fecha de obtención.");
        await Send(HttpMethod.Post, $"api/Tecnicos/{secondId}/especialidades", relation, 201);
        await Send(HttpMethod.Post, $"api/Tecnicos/{thirdId}/especialidades", relation, 201);
        await Send(HttpMethod.Post, associationPath, relation with { IdEspecialidad = otraId }, 201);

        var filtered = await Send(HttpMethod.Get, $"api/Tecnicos/disponibles/by-especialidad/{especialidadId}", null, 200);
        check(filtered.GetProperty("data").GetArrayLength() == 1 && filtered.GetProperty("data")[0].GetProperty("idTecnico").GetInt32() == id,
            "Filtro: incluyó técnicos ocupados/inactivos o perdió al disponible.");
        await Send(HttpMethod.Get, "api/Tecnicos/disponibles/by-especialidad/0", null, 400);
        var noMatches = await Send(HttpMethod.Get, "api/Tecnicos/disponibles/by-especialidad/999", null, 200);
        check(noMatches.GetProperty("data").GetArrayLength() == 0, "Filtro sin coincidencias no devuelve [].");

        await Send(HttpMethod.Put, $"api/Tecnicos/{id}", input with { NombreCompleto = "Ana Actualizada", TarifaHora = 5000 }, 200);
        var updated = await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 200);
        check(updated.GetProperty("data").GetProperty("nombreCompleto").GetString() == "Ana Actualizada", "PUT técnico no quedó guardado.");
        check(updated.GetProperty("data").GetProperty("especialidades").GetArrayLength() == 2, "PUT técnico eliminó sus especialidades.");
        await Send(HttpMethod.Put, $"api/Especialidades/{especialidadId}", new { Nombre = "Electricidad industrial", Descripcion = "Actualizada" }, 200);
        var renamed = await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 200);
        check(renamed.GetProperty("data").GetProperty("especialidades").EnumerateArray().Any(e => e.GetProperty("nombreEspecialidad").GetString() == "Electricidad industrial"),
            "PUT especialidad no se refleja en las relaciones.");

        await Send(HttpMethod.Delete, associationPath + $"/{especialidadId}", null, 200);
        var afterRemoval = await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 200);
        check(afterRemoval.GetProperty("data").GetProperty("especialidades").GetArrayLength() == 1, "Desasociación quitó otras relaciones o no persistió.");
        await Send(HttpMethod.Get, $"api/Especialidades/{especialidadId}", null, 200);
        var otherTechnician = await Send(HttpMethod.Get, $"api/Tecnicos/{secondId}", null, 200);
        check(otherTechnician.GetProperty("data").GetProperty("especialidades").GetArrayLength() == 1, "Desasociación afectó a otro técnico.");
        await Send(HttpMethod.Delete, associationPath + $"/{especialidadId}", null, 404);
        await Send(HttpMethod.Delete, $"api/Tecnicos/999/especialidades/{especialidadId}", null, 404);
        await Send(HttpMethod.Delete, associationPath + "/0", null, 400);

        fixture.TecnicosConOrdenes.Add(id);
        await Send(HttpMethod.Delete, $"api/Tecnicos/{id}", null, 409);
        await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 200);
        fixture.TecnicosConOrdenes.Remove(id);
        await Send(HttpMethod.Delete, $"api/Tecnicos/{id}", null, 200);
        await Send(HttpMethod.Get, $"api/Tecnicos/{id}", null, 404);
        check(fixture.Relaciones.All(r => r.IdTecnico != id), "DELETE técnico dejó vínculos huérfanos.");
        await Send(HttpMethod.Get, $"api/Especialidades/{otraId}", null, 200);
        await Send(HttpMethod.Delete, $"api/Tecnicos/{id}", null, 404);

        // Una especialidad aún vinculada conserva su integridad referencial.
        await Send(HttpMethod.Delete, $"api/Especialidades/{especialidadId}", null, 409);
        await Send(HttpMethod.Get, $"api/Especialidades/{especialidadId}", null, 200);

        using var scope = services.CreateScope();
        var tecnicoService = scope.ServiceProvider.GetRequiredService<ITecnicoService>();
        var invalidDirect = await tecnicoService.AddAsync(input with { TarifaHora = -1 });
        check(invalidDirect.Status == 400, "Application permitió tarifa negativa sin pasar por MVC.");
        var especialidadService = scope.ServiceProvider.GetRequiredService<IEspecialidadService>();
        var invalidSpecialty = await especialidadService.AddAsync(new EspecialidadCreateDto { Nombre = " ", Descripcion = "Prueba" });
        check(invalidSpecialty.Status == 400, "Application permitió especialidad vacía sin pasar por MVC.");
    }
}
