using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class RepuestosOrdenChecks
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
        var usadosOriginales = orden.RepuestosUtilizados;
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
                $"Repuestos de orden: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Repuestos de orden: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()),
                "Repuestos de orden: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo,
                    "Repuestos de orden: código de error incorrecto.");
            return body;
        }

        static void EstadoOrden(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.IdEstadoOrden = id;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = id, Nombre = nombre };
        }

        try
        {
            var alertas = ((NotificadorStockPrueba)services.GetRequiredService<INotificadorStock>()).Alertas;
            alertas.Clear();
            fixture.HistorialOrdenes.Clear();
            fixture.RepuestosConsumidos.Clear();
            fixture.RepuestosPendientes.Clear();
            orden.RepuestosUtilizados = null!;
            fixture.RepuestoParaUso = new Repuesto
            {
                IdRepuesto = 10,
                Codigo = "REP-010",
                Nombre = "Pastillas de freno",
                Descripcion = "Juego delantero",
                UnidadMedida = "Juego",
                StockActual = 10m,
                StockMinimo = 8m,
                RepuestoProveedores =
                [
                    new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 1, PrecioOfrecido = 100m, TiempoEntregaDias = 5 },
                    new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 2, PrecioOfrecido = 120m, TiempoEntregaDias = 1 }
                ]
            };

            const string agregar = "api/OrdenesMantenimiento/13/repuestos";
            var solicitud = new { IdRepuesto = 10, Cantidad = 2m };
            await Post(agregar, solicitud, 401, null, "AUTENTICACION_REQUERIDA");
            await Post(agregar, solicitud, 403, administrador, "ACCESO_DENEGADO");
            await Post(agregar, solicitud, 403, solicitante, "ACCESO_DENEGADO");
            await Post(agregar, new { IdRepuesto = 0, Cantidad = 0m }, 400, coordinador, "VALIDACION");
            await Post("api/OrdenesMantenimiento/999999/repuestos", solicitud, 404, coordinador, "NO_ENCONTRADO");

            EstadoOrden(orden, 5, EstadosOrden.Aprobada);
            await Post(agregar, solicitud, 409, coordinador, "ESTADO_ORDEN_INVALIDO");
            EstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            await Post(agregar, new { IdRepuesto = 999, Cantidad = 2m }, 404, coordinador, "NO_ENCONTRADO");

            var consumido = (await Post(agregar, solicitud, 201, coordinador)).GetProperty("data");
            check(consumido.GetProperty("estado").GetString() == "Consumido"
                && consumido.GetProperty("stockDisponible").GetDecimal() == 8m
                && consumido.GetProperty("costoUnitarioAplicado").GetDecimal() == 100m
                && consumido.GetProperty("subtotal").GetDecimal() == 200m,
                "El consumo no conservó stock, costo recomendado y subtotal correctos.");
            check(fixture.RepuestoParaUso.StockActual == 8m
                && fixture.RepuestosConsumidos.Count == 1
                && fixture.RepuestosConsumidos[0].Cantidad == 2m
                && orden.RepuestosUtilizados.DetallesRepuestoOrden.Sum(item => item.Subtotal) == 200m,
                "El consumo no actualizó inventario y costo dentro del registro.");
            check(fixture.HistorialOrdenes.Count == 0
                && orden.EstadoOrden.Nombre == EstadosOrden.EnEjecucion,
                "Un consumo con stock cambió indebidamente el estado de la orden.");
            check(alertas.IsEmpty, "Llegar exactamente al mínimo no debe publicar una alerta.");

            var stockAntes = fixture.RepuestoParaUso.StockActual;
            var pendiente = (await Post(agregar, new { IdRepuesto = 10, Cantidad = 20m }, 201, coordinador))
                .GetProperty("data");
            check(pendiente.GetProperty("estado").GetString() == "Pendiente"
                && pendiente.GetProperty("stockDisponible").GetDecimal() == stockAntes
                && pendiente.GetProperty("costoUnitarioAplicado").ValueKind == JsonValueKind.Null
                && pendiente.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.EnEsperaDeRepuesto,
                "La falta de stock no devolvió el pendiente y el estado esperados.");
            check(pendiente.GetProperty("accionesDisponibles").EnumerateArray().Select(item => item.GetString())
                    .SequenceEqual([AccionesOrden.Reanudar, AccionesOrden.Cancelar]),
                "La espera de repuesto devolvió acciones incorrectas.");
            check(fixture.RepuestoParaUso.StockActual == stockAntes
                && fixture.RepuestosPendientes.Count == 1
                && fixture.RepuestosPendientes[0].CantidadPendiente == 20m
                && fixture.RepuestosPendientes[0].Estado == "Pendiente",
                "La falta de stock descontó inventario o no guardó la cantidad completa pendiente.");
            check(fixture.HistorialOrdenes.Count == 1
                && fixture.HistorialOrdenes[0].IdEstadoAnterior == 3
                && fixture.HistorialOrdenes[0].IdEstadoNuevo == 6
                && fixture.HistorialOrdenes[0].IdUsuario == 2
                && fixture.HistorialOrdenes[0].FechaCambio.Kind == DateTimeKind.Utc,
                "La espera automática no registró correctamente el historial.");
            check(alertas.IsEmpty, "Registrar un pendiente no modificó el stock y no debe publicar.");

            EstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            await Post(agregar, new { IdRepuesto = 10, Cantidad = 1m }, 201, coordinador);
            await Post(agregar, new { IdRepuesto = 10, Cantidad = 1m }, 201, coordinador);
            var alerta = alertas.Single();
            check(alerta.Anterior == 8m && alerta.Actual == 7m && alerta.Minimo == 8m,
                "El cruce debe emitir una sola alerta con los valores del consumo confirmado.");
            fixture.RepuestoParaUso.StockActual = 5m;
            fixture.RepuestoParaUso.RepuestoProveedores.Clear();
            await Post(agregar, new { IdRepuesto = 10, Cantidad = 1m }, 409, coordinador, "PROVEEDOR_REQUERIDO");
            check(fixture.RepuestoParaUso.StockActual == 5m,
                "Un repuesto sin proveedor alteró el stock.");

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.AgregarRepuestoAsync(
                0, new OrdenRepuestoCreateDto(), 2, RolesOrden.CoordinadorTecnico)).Status == 400,
                "Application aceptó datos inválidos al agregar un repuesto.");
        }
        finally
        {
            orden.IdEstadoOrden = idEstadoOriginal;
            orden.EstadoOrden = estadoOriginal;
            orden.RepuestosUtilizados = usadosOriginales;
            fixture.HistorialOrdenes.Clear();
            fixture.RepuestosConsumidos.Clear();
            fixture.RepuestosPendientes.Clear();
            fixture.RepuestoParaUso = null;
        }
    }
}
