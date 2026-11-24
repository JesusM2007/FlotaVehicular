using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

public static class ConsultaRepuestosOrdenChecks
{
    public static async Task RunAsync(
        HttpClient client,
        IServiceProvider services,
        IJwtTokenService tokens,
        Action<bool, string> check)
    {
        var repository = services.GetRequiredService<IOrdenMantenimientoRepository>();
        var orden = (await repository.GetByIdAsync(13))!;
        var usadosOriginales = orden.RepuestosUtilizados;
        var pendientesOriginales = orden.RepuestosPendientesOrden;
        var admin = tokens.CreateToken(1, "admin", "Administrador", "Administrador").Token;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        var propietario = tokens.CreateToken(
            orden.IdUsuarioSolicitante, "propietario", "Propietario", "Solicitante/Consulta").Token;
        var ajeno = tokens.CreateToken(
            orden.IdUsuarioSolicitante + 100, "ajeno", "Ajeno", "Solicitante/Consulta").Token;

        async Task<JsonElement> Get(string path, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status,
                $"Consulta de repuestos: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status,
                "Consulta de repuestos: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()),
                "Consulta de repuestos: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo,
                    "Consulta de repuestos: código incorrecto.");
            return body;
        }

        try
        {
            var consumido = new Repuesto
            {
                IdRepuesto = 30,
                Codigo = "REP-030",
                Nombre = "Filtro de aceite",
                Descripcion = "Prueba",
                UnidadMedida = "Unidad",
                StockActual = 4m
            };
            var pendiente = new Repuesto
            {
                IdRepuesto = 31,
                Codigo = "REP-031",
                Nombre = "Banda",
                Descripcion = "Prueba",
                UnidadMedida = "Unidad",
                StockActual = 1m
            };
            orden.RepuestosUtilizados = new RepuestosUtilizados
            {
                IdRepuestosUtilizados = 1,
                IdOrdenMantenimiento = 13,
                DetallesRepuestoOrden =
                [
                    new DetalleRepuestoOrden
                    {
                        IdDetalleRepuestoOrden = 1,
                        IdRepuestosUtilizados = 1,
                        IdRepuesto = 30,
                        Cantidad = 2m,
                        CostoUnitarioAplicado = 15m,
                        FechaUso = DateTime.UtcNow,
                        Repuesto = consumido
                    }
                ]
            };
            orden.RepuestosPendientesOrden =
            [
                new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = 1,
                    IdOrdenMantenimiento = 13,
                    IdRepuesto = 31,
                    CantidadPendiente = 5m,
                    FechaSolicitud = DateTime.UtcNow,
                    Estado = "Pendiente",
                    Repuesto = pendiente
                },
                new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = 2,
                    IdOrdenMantenimiento = 13,
                    IdRepuesto = 31,
                    CantidadPendiente = 2m,
                    FechaSolicitud = DateTime.UtcNow.AddMinutes(-1),
                    Estado = "Atendido",
                    Repuesto = pendiente
                }
            ];

            const string ruta = "api/OrdenesMantenimiento/13/repuestos";
            await Get(ruta, 401, null, "AUTENTICACION_REQUERIDA");
            await Get("api/OrdenesMantenimiento/999999/repuestos", 404, admin, "NO_ENCONTRADO");
            await Get(ruta, 403, ajeno, "ACCESO_DENEGADO");

            var respuesta = (await Get(ruta, 200, admin)).GetProperty("data");
            check(respuesta.GetProperty("idOrdenMantenimiento").GetInt32() == 13
                && respuesta.GetProperty("subtotalRepuestos").GetDecimal() == 30m,
                "La consulta no devolvió el identificador y subtotal correctos.");
            var consumidos = respuesta.GetProperty("consumidos");
            check(consumidos.GetArrayLength() == 1
                && consumidos[0].GetProperty("codigo").GetString() == "REP-030"
                && consumidos[0].GetProperty("cantidad").GetDecimal() == 2m
                && consumidos[0].GetProperty("costoUnitarioAplicado").GetDecimal() == 15m
                && consumidos[0].GetProperty("subtotal").GetDecimal() == 30m
                && consumidos[0].GetProperty("estado").GetString() == "Consumido",
                "La línea consumida no conserva cantidad, costo histórico y subtotal.");
            var pendientes = respuesta.GetProperty("pendientes");
            check(pendientes.GetArrayLength() == 1
                && pendientes[0].GetProperty("codigo").GetString() == "REP-031"
                && pendientes[0].GetProperty("cantidad").GetDecimal() == 5m
                && pendientes[0].GetProperty("stockDisponible").GetDecimal() == 1m
                && pendientes[0].GetProperty("costoUnitarioAplicado").ValueKind == JsonValueKind.Null
                && pendientes[0].GetProperty("subtotal").GetDecimal() == 0m
                && pendientes[0].GetProperty("estado").GetString() == "Pendiente",
                "La línea pendiente se sumó o no mostró el stock disponible.");

            await Get(ruta, 200, coordinador);
            await Get(ruta, 200, propietario);
        }
        finally
        {
            orden.RepuestosUtilizados = usadosOriginales;
            orden.RepuestosPendientesOrden = pendientesOriginales;
        }
    }
}
