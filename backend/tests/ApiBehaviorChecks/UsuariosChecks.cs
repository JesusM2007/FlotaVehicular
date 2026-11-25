using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using ProyectoMaquinaIndustrial;
using ProyectoMaquinaIndustrial.Controllers;

public static class UsuariosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakeUsuarioRepository repository,
        IJwtTokenService tokens, Action<bool, string> check)
    {
        using var scope = services.CreateScope();
        check(scope.ServiceProvider.GetRequiredService<IUsuarioService>() is not null, "No se resolvió IUsuarioService");
        var policy = typeof(UsuarioController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>().Single();
        check(policy.Policy == AuthorizationPolicies.AdminOnly, "Usuarios no está protegido con AdminOnly");
        check(!typeof(UsuarioDto).GetProperties().Any(p => p.Name.Contains("Password")), "El DTO de salida expone contraseñas");

        async Task<JsonElement> Send(HttpMethod method, string path, int expected, string? role = "Administrador", object? data = null, string? token = null)
        {
            using var request = new HttpRequestMessage(method, path);
            if (token is not null || role is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token ?? tokens.CreateToken(1, "admin", "Administrador", role!).Token);
            if (data is not null) request.Content = JsonContent.Create(data);
            using var response = await client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == expected, $"{method} {path}: esperado {expected}, recibido {(int)response.StatusCode}");
            var body = JsonDocument.Parse(content).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == expected, "Status inconsistente");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Falta traceId");
            if (path.StartsWith("api/Usuarios"))
                check(!content.Contains("password", StringComparison.OrdinalIgnoreCase) || expected == 400,
                    "La respuesta de usuarios expone una contraseña");
            if (expected == 201)
                check(response.Headers.Location is not null, "El registro no incluye Location");
            return body;
        }

        var routes = new[]
        {
            (HttpMethod.Get, "api/Usuarios"), (HttpMethod.Get, "api/Usuarios/1"),
            (HttpMethod.Get, "api/Usuarios/roles"),
            (HttpMethod.Post, "api/Usuarios"), (HttpMethod.Put, "api/Usuarios/1"),
            (HttpMethod.Put, "api/Usuarios/1/activar"), (HttpMethod.Put, "api/Usuarios/1/desactivar")
        };
        foreach (var (method, path) in routes)
        {
            await Send(method, path, 401, role: null);
            foreach (var role in new[] { "Coordinador/Técnico", "Solicitante/Consulta" })
                await Send(method, path, 403, role);
        }
        await Send(HttpMethod.Get, "api/Usuarios", 401, token: "token-invalido");
        var roles = (await Send(HttpMethod.Get, "api/Usuarios/roles", 200)).GetProperty("data");
        check(roles.EnumerateArray().Select(rol => rol.GetProperty("nombre").GetString())
            .SequenceEqual(new[] { "Administrador", "Coordinador/Técnico", "Solicitante/Consulta" }),
            "El catálogo de roles no devolvió los roles esperados");
        await Send(HttpMethod.Get, "api/Usuarios/9999", 404);
        await Send(HttpMethod.Get, "api/Usuarios?idRol=0", 400);
        await Send(HttpMethod.Post, "api/Usuarios", 400, data: new { });

        var password = Guid.NewGuid().ToString("N");
        object Create(string login = "nuevo", int idRol = 2) => new { nombreCompleto = "Usuario de prueba", login, password, idRol };
        var start = DateTime.UtcNow;
        var created = await Send(HttpMethod.Post, "api/Usuarios", 201, data: Create());
        var data = created.GetProperty("data");
        var id = data.GetProperty("idUsuario").GetInt32();
        check(data.GetProperty("activo").GetBoolean(), "El usuario nuevo está inactivo");
        check(data.GetProperty("rol").GetString() == "Coordinador/Técnico", "Rol incorrecto");
        check(data.GetProperty("fechaCreacion").GetDateTime() >= start, "No se registró FechaCreacion");
        check(data.GetProperty("fechaUltimoAcceso").ValueKind == JsonValueKind.Null, "Un alta registró un acceso");
        check(!data.GetProperty("tieneActividad").GetBoolean(), "Un alta tiene actividad inexistente");
        var saved = (await repository.GetByIdAsync(id))!;
        var hash = saved.PasswordHash;
        check(hash != password && BCrypt.Net.BCrypt.Verify(password, hash), "No se guardó BCrypt");
        await Send(HttpMethod.Post, "api/Usuarios", 409, data: Create("NUEVO"));
        await Send(HttpMethod.Post, "api/Usuarios", 400, data: Create("otro", 9999));
        await Send(HttpMethod.Post, "api/Usuarios", 400, data: Create("login con espacios"));

        var filtered = await Send(HttpMethod.Get, "api/Usuarios?idRol=2&activo=true", 200);
        check(filtered.GetProperty("data").EnumerateArray().All(u => u.GetProperty("idRol").GetInt32() == 2
            && u.GetProperty("activo").GetBoolean()), "Los filtros no se aplicaron");
        check(filtered.GetProperty("data").GetArrayLength() == 2, "El filtro excluyó usuarios válidos");

        object Update(string? newPassword = "", int idRol = 3, string login = "editado")
            => new { nombreCompleto = "Usuario modificado", login, password = newPassword, idRol, idUsuarioAutenticado = 9999 };
        await Send(HttpMethod.Put, $"api/Usuarios/{id}", 200, data: Update());
        check((await repository.GetByIdAsync(id))!.PasswordHash == hash, "Una contraseña vacía cambió el hash");
        var changed = await Send(HttpMethod.Get, $"api/Usuarios/{id}", 200);
        check(changed.GetProperty("data").GetProperty("rol").GetString() == "Solicitante/Consulta", "No se actualizó el rol");
        var newPassword = Guid.NewGuid().ToString("N");
        await Send(HttpMethod.Put, $"api/Usuarios/{id}", 200, data: Update(newPassword));
        check(BCrypt.Net.BCrypt.Verify(newPassword, (await repository.GetByIdAsync(id))!.PasswordHash), "No cambió la contraseña");
        await Send(HttpMethod.Put, $"api/Usuarios/{id}", 200, data: Update(null));
        await Send(HttpMethod.Put, $"api/Usuarios/{id}", 409, data: Update(login: "abogantes"));
        await Send(HttpMethod.Put, $"api/Usuarios/{id}", 400, data: Update(idRol: 9999));
        await Send(HttpMethod.Put, "api/Usuarios/9999", 404, data: Update());
        await Send(HttpMethod.Put, "api/Usuarios/1", 409, data: Update(login: "admin"));
        await Send(HttpMethod.Put, "api/Usuarios/1/desactivar", 409);
        await Send(HttpMethod.Put, "api/Usuarios/9999/activar", 404);
        await Send(HttpMethod.Put, "api/Usuarios/9999/desactivar", 404);

        async Task<JsonElement> Login(string secret, int expected)
            => await Send(HttpMethod.Post, "api/Auth/login", expected, role: null, data: new { login = "editado", password = secret });
        await Login(password, 401);
        check((await repository.GetByIdAsync(id))!.FechaUltimoAcceso is null, "Credenciales incorrectas actualizaron el acceso");
        var loginStart = DateTime.UtcNow;
        var loginResult = await Login(newPassword, 200);
        var access = (await repository.GetByIdAsync(id))!.FechaUltimoAcceso;
        check(access >= loginStart, "Un login correcto no actualizó el acceso");
        var jwt = loginResult.GetProperty("data").GetProperty("token").GetString()!;
        await Send(HttpMethod.Get, "api/Auth/me", 200, token: jwt);

        await Send(HttpMethod.Put, $"api/Usuarios/{id}/desactivar", 200);
        await Login(newPassword, 401);
        check((await repository.GetByIdAsync(id))!.FechaUltimoAcceso == access, "Un login inactivo actualizó el acceso");
        var inactive = await Send(HttpMethod.Get, "api/Usuarios?activo=false", 200);
        check(inactive.GetProperty("data").EnumerateArray().Any(u => u.GetProperty("idUsuario").GetInt32() == id), "El usuario se eliminó físicamente");
        await Send(HttpMethod.Put, $"api/Usuarios/{id}/activar", 200);
        await Login(newPassword, 200);

        // El indicador considera cada relación, sin convertir el acceso al sistema en actividad de negocio.
        var entity = (await repository.GetByIdAsync(id))!;
        foreach (var activity in new Action[]
        {
            () => entity.OrdenesSolicitadas.Add(new OrdenMantenimiento()),
            () => entity.LecturasUsoRegistradas.Add(new LecturaUsoActivo()),
            () => entity.HistorialesEstadoActivo.Add(new HistorialEstadoActivo()),
            () => entity.HistorialesEstadoOrden.Add(new HistorialEstadoOrden())
        })
        {
            activity();
            var detail = await Send(HttpMethod.Get, $"api/Usuarios/{id}", 200);
            check(detail.GetProperty("data").GetProperty("tieneActividad").GetBoolean(), "No se detectó actividad");
            entity.OrdenesSolicitadas.Clear();
            entity.LecturasUsoRegistradas.Clear();
            entity.HistorialesEstadoActivo.Clear();
            entity.HistorialesEstadoOrden.Clear();
        }
        var logs = services.GetServices<Microsoft.Extensions.Logging.ILoggerProvider>().OfType<CapturedLogs>().Single();
        check(!logs.Entries.Any(l => l.Message.Contains(password) || l.Message.Contains(newPassword) || l.Message.Contains(hash)), "Los logs exponen credenciales");

        using var openapi = JsonDocument.Parse(await client.GetStringAsync("openapi/v1.json"));
        var paths = openapi.RootElement.GetProperty("paths");
        check(paths.GetProperty("/api/Usuarios").TryGetProperty("post", out _), "Falta registrar usuarios en OpenAPI");
        check(paths.GetProperty("/api/Usuarios/{id}/desactivar").TryGetProperty("put", out _), "Falta desactivar en OpenAPI");
    }
}
