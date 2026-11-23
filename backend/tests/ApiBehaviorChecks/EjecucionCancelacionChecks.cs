using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class EjecucionCancelacionChecks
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
        var estadoOrdenOriginal = orden.EstadoOrden;
        var idEstadoOrdenOriginal = orden.IdEstadoOrden;
        var estadoActivoOriginal = orden.Activo.EstadoActivo;
        var idEstadoActivoOriginal = orden.Activo.IdEstadoActivo;
        var fechaCierreOriginal = orden.FechaCierre;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", RolesOrden.CoordinadorTecnico).Token;
        var administrador = tokens.CreateToken(1, "admin", "Administrador", RolesOrden.Administrador).Token;
        var solicitante = tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token;

        async Task<JsonElement> Post(string path, object payload, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(payload) };
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status,
                $"Ejecución/cancelación: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Ejecución/cancelación: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()),
                "Ejecución/cancelación: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo,
                    "Ejecución/cancelación: código de error incorrecto.");
            return body;
        }

        static void AsignarEstadoOrden(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.IdEstadoOrden = id;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = id, Nombre = nombre };
        }

        static void AsignarEstadoActivo(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.Activo.IdEstadoActivo = id;
            orden.Activo.EstadoActivo = new EstadoActivo { IdEstadoActivo = id, Nombre = nombre };
        }

        try
        {
            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = false;
            AsignarEstadoOrden(orden, 5, EstadosOrden.Aprobada);
            AsignarEstadoActivo(orden, 1, "Operativo");

            const string iniciar = "api/OrdenesMantenimiento/13/iniciar";
            await Post(iniciar, new { }, 401, null, "AUTENTICACION_REQUERIDA");
            await Post(iniciar, new { }, 403, administrador, "ACCESO_DENEGADO");
            await Post(iniciar, new { }, 403, solicitante, "ACCESO_DENEGADO");
            await Post("api/OrdenesMantenimiento/999999/iniciar", new { }, 404, coordinador, "NO_ENCONTRADO");

            AsignarEstadoActivo(orden, 3, "Fuera de Servicio");
            await Post(iniciar, new { }, 409, coordinador, "ACTIVO_BLOQUEADO");
            check(fixture.HistorialOrdenes.Count == 0 && fixture.HistorialActivos.Count == 0,
                "Un activo bloqueado generó historiales.");

            AsignarEstadoActivo(orden, 1, "Operativo");
            var iniciada = (await Post(iniciar, new { }, 200, coordinador)).GetProperty("data");
            check(iniciada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.EnEjecucion
                && iniciada.GetProperty("estadoActivo").GetString() == "En Mantenimiento",
                "Iniciar no actualizó conjuntamente la orden y el activo.");
            check(iniciada.GetProperty("accionesDisponibles").EnumerateArray().Select(item => item.GetString())
                    .SequenceEqual([AccionesOrden.Completar, AccionesOrden.Cancelar]),
                "Iniciar devolvió acciones incorrectas.");
            check(fixture.HistorialOrdenes.Count == 1
                && fixture.HistorialOrdenes[0].IdEstadoAnterior == 5
                && fixture.HistorialOrdenes[0].IdEstadoNuevo == 3
                && fixture.HistorialOrdenes[0].IdUsuario == 2
                && fixture.HistorialOrdenes[0].FechaCambio.Kind == DateTimeKind.Utc,
                "Iniciar no registró correctamente el historial de la orden.");
            check(fixture.HistorialActivos.Count == 1
                && fixture.HistorialActivos[0].IdEstadoAnterior == 1
                && fixture.HistorialActivos[0].IdEstadoNuevo == 2
                && fixture.HistorialActivos[0].IdOrdenMantenimiento == 13
                && fixture.HistorialActivos[0].IdUsuario == 2
                && fixture.HistorialActivos[0].FechaCambio.Kind == DateTimeKind.Utc,
                "Iniciar no registró correctamente el historial vinculado del activo.");
            await Post(iniciar, new { }, 409, coordinador, "TRANSICION_INVALIDA");

            const string cancelar = "api/OrdenesMantenimiento/13/cancelar";
            await Post(cancelar, new { Observacion = "No procede." }, 403, solicitante, "ACCESO_DENEGADO");
            var cancelada = (await Post(cancelar, new { Observacion = "  Trabajo suspendido.  " }, 200, administrador))
                .GetProperty("data");
            check(cancelada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.Cancelada
                && cancelada.GetProperty("estadoActivo").GetString() == "Operativo"
                && cancelada.GetProperty("fechaCierre").GetDateTime().Kind == DateTimeKind.Utc,
                "Cancelar no cerró la orden ni devolvió el activo a Operativo.");
            check(fixture.HistorialOrdenes.Count == 2
                && fixture.HistorialOrdenes[1].IdEstadoAnterior == 3
                && fixture.HistorialOrdenes[1].IdEstadoNuevo == 8
                && fixture.HistorialOrdenes[1].Observacion == "Trabajo suspendido.",
                "Cancelar no registró el historial normalizado de la orden.");
            check(fixture.HistorialActivos.Count == 2
                && fixture.HistorialActivos[1].IdEstadoAnterior == 2
                && fixture.HistorialActivos[1].IdEstadoNuevo == 1
                && fixture.HistorialActivos[1].IdOrdenMantenimiento == 13,
                "Cancelar no registró el retorno del activo a Operativo.");
            await Post(cancelar, new { }, 409, administrador, "TRANSICION_INVALIDA");

            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = true;
            orden.FechaCierre = null;
            AsignarEstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            AsignarEstadoActivo(orden, 2, "En Mantenimiento");
            var canceladaConOtraOrden = (await Post(cancelar, new { }, 200, coordinador)).GetProperty("data");
            check(canceladaConOtraOrden.GetProperty("estadoActivo").GetString() == "En Mantenimiento"
                && fixture.HistorialActivos.Count == 0,
                "Cancelar alteró el activo aunque existe otra orden activa.");

            fixture.ExisteOtraOrdenActiva = false;
            orden.FechaCierre = null;
            AsignarEstadoOrden(orden, 1, EstadosOrden.Solicitada);
            AsignarEstadoActivo(orden, 3, "Fuera de Servicio");
            var canceladaAdministrativa = (await Post(cancelar, new { }, 200, administrador)).GetProperty("data");
            check(canceladaAdministrativa.GetProperty("estadoActivo").GetString() == "Fuera de Servicio",
                "Cancelar sobrescribió un estado administrativo del activo.");

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.IniciarEjecucionAsync(0, 2, RolesOrden.CoordinadorTecnico)).Status == 400,
                "Application aceptó iniciar una orden con id inválido.");
            check((await service.CancelarAsync(0, new OrdenCancelacionDto(), 1, RolesOrden.Administrador)).Status == 400,
                "Application aceptó cancelar una orden con id inválido.");
        }
        finally
        {
            orden.IdEstadoOrden = idEstadoOrdenOriginal;
            orden.EstadoOrden = estadoOrdenOriginal;
            orden.Activo.IdEstadoActivo = idEstadoActivoOriginal;
            orden.Activo.EstadoActivo = estadoActivoOriginal;
            orden.FechaCierre = fechaCierreOriginal;
            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = false;
        }
    }
}
