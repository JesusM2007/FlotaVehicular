using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class TransicionesOrdenChecks
{
    public static async Task RunAsync(
        HttpClient client,
        IServiceProvider services,
        IJwtTokenService tokens,
        Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var fixture = (FakeRepository)repository;
        var orden = (await repository.GetByIdAsync(13))!;
        var estadoOriginal = orden.EstadoOrden;
        var idEstadoOriginal = orden.IdEstadoOrden;
        var diagnosticoOriginal = orden.Diagnostico;
        var prioridadOriginal = orden.Prioridad;
        var fechaOriginal = orden.FechaProgramada;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", RolesOrden.CoordinadorTecnico).Token;
        var administrador = tokens.CreateToken(1, "admin", "Administrador", RolesOrden.Administrador).Token;
        var solicitante = tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token;

        async Task<JsonElement> Post(string path, object? payload, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path);
            request.Content = JsonContent.Create(payload);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status,
                $"Transición: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Transición: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Transición: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo, "Transición: código de error incorrecto.");
            return body;
        }

        try
        {
            orden.IdEstadoOrden = 1;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = 1, Nombre = EstadosOrden.Solicitada };
            fixture.HistorialOrdenes.Clear();

            const string diagnosticar = "api/OrdenesMantenimiento/13/diagnosticar";
            var diagnostico = new { Diagnostico = "Desgaste irregular en el sistema de frenos.", Prioridad = "Alta" };
            await Post(diagnosticar, diagnostico, 401, null, "AUTENTICACION_REQUERIDA");
            await Post(diagnosticar, diagnostico, 403, administrador, "ACCESO_DENEGADO");
            await Post(diagnosticar, diagnostico, 403, solicitante, "ACCESO_DENEGADO");
            await Post(diagnosticar, new { }, 400, coordinador, "VALIDACION");
            await Post("api/OrdenesMantenimiento/0/diagnosticar", diagnostico, 400, coordinador, "VALIDACION");
            await Post("api/OrdenesMantenimiento/999999/diagnosticar", diagnostico, 404, coordinador, "NO_ENCONTRADO");

            var diagnosticada = (await Post(diagnosticar, diagnostico, 200, coordinador)).GetProperty("data");
            check(diagnosticada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.Diagnosticada
                && diagnosticada.GetProperty("diagnostico").GetString() == diagnostico.Diagnostico
                && diagnosticada.GetProperty("prioridad").GetString() == "Alta",
                "Diagnosticar no guardó estado, diagnóstico y prioridad.");
            check(diagnosticada.GetProperty("accionesDisponibles").EnumerateArray()
                    .Select(item => item.GetString()).SequenceEqual([AccionesOrden.Cancelar]),
                "Diagnosticar devolvió acciones incorrectas para Coordinador/Técnico.");
            var historialDiagnostico = fixture.HistorialOrdenes.Single();
            check(historialDiagnostico.IdEstadoAnterior == 1 && historialDiagnostico.IdEstadoNuevo == 2
                && historialDiagnostico.IdUsuario == 2 && historialDiagnostico.FechaCambio.Kind == DateTimeKind.Utc,
                "Diagnosticar no registró el historial con usuario y fecha UTC.");
            await Post(diagnosticar, diagnostico, 409, coordinador, "TRANSICION_INVALIDA");

            const string aprobar = "api/OrdenesMantenimiento/13/aprobar";
            await Post(aprobar, new { FechaProgramada = DateTime.UtcNow.AddDays(1) }, 403, coordinador, "ACCESO_DENEGADO");
            await Post(aprobar, new { FechaProgramada = DateTime.UtcNow.AddDays(-1) }, 400, administrador, "VALIDACION");
            check(orden.EstadoOrden.Nombre == EstadosOrden.Diagnosticada && fixture.HistorialOrdenes.Count == 1,
                "Una aprobación inválida modificó la orden o el historial.");
            var programada = DateTime.UtcNow.Date.AddDays(1).AddHours(9);
            var aprobada = (await Post(aprobar, new { FechaProgramada = programada }, 200, administrador)).GetProperty("data");
            check(aprobada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.Aprobada
                && aprobada.GetProperty("fechaProgramada").GetDateTime() == programada,
                "Aprobar no guardó el estado y la fecha programada.");
            check(fixture.HistorialOrdenes.Count == 2
                && fixture.HistorialOrdenes[1].IdEstadoAnterior == 2
                && fixture.HistorialOrdenes[1].IdEstadoNuevo == 5
                && fixture.HistorialOrdenes[1].IdUsuario == 1,
                "Aprobar no registró el historial correcto.");

            orden.IdEstadoOrden = 2;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = 2, Nombre = EstadosOrden.Diagnosticada };
            const string rechazar = "api/OrdenesMantenimiento/13/rechazar";
            await Post(rechazar, new { Observacion = "No procede." }, 403, coordinador, "ACCESO_DENEGADO");
            var rechazada = (await Post(rechazar, new { Observacion = "  Reparación no autorizada.  " }, 200, administrador))
                .GetProperty("data");
            check(rechazada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.Rechazada
                && rechazada.GetProperty("accionesDisponibles").GetArrayLength() == 0,
                "Rechazar no dejó la orden en estado final sin acciones.");
            check(fixture.HistorialOrdenes.Count == 3
                && fixture.HistorialOrdenes[2].IdEstadoAnterior == 2
                && fixture.HistorialOrdenes[2].IdEstadoNuevo == 7
                && fixture.HistorialOrdenes[2].Observacion == "Reparación no autorizada.",
                "Rechazar no guardó la observación normalizada en el historial.");
            await Post(rechazar, new { }, 409, administrador, "TRANSICION_INVALIDA");

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.DiagnosticarAsync(0, new OrdenDiagnosticoDto(), 2, RolesOrden.CoordinadorTecnico)).Status == 400,
                "Application aceptó un diagnóstico inválido.");
        }
        finally
        {
            orden.IdEstadoOrden = idEstadoOriginal;
            orden.EstadoOrden = estadoOriginal;
            orden.Diagnostico = diagnosticoOriginal;
            orden.Prioridad = prioridadOriginal;
            orden.FechaProgramada = fechaOriginal;
            fixture.HistorialOrdenes.Clear();
        }
    }
}
