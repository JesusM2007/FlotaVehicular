using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class ReanudarOrdenChecks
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

        async Task<JsonElement> Post(string path, int status, string? token, string? codigo = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status,
                $"Reanudar: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Reanudar: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()),
                "Reanudar: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo,
                    "Reanudar: código de error incorrecto.");
            return body;
        }

        static void EstadoOrden(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.IdEstadoOrden = id;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = id, Nombre = nombre };
        }

        static Repuesto CrearRepuesto(int id, string codigo, decimal stock, decimal precio)
            => new()
            {
                IdRepuesto = id,
                Codigo = codigo,
                Nombre = "Repuesto " + codigo,
                Descripcion = "Prueba",
                UnidadMedida = "Unidad",
                StockActual = stock,
                RepuestoProveedores =
                [
                    new RepuestoProveedor
                    {
                        IdRepuesto = id,
                        IdProveedor = id,
                        PrecioOfrecido = precio,
                        TiempoEntregaDias = 2
                    }
                ]
            };

        try
        {
            fixture.HistorialOrdenes.Clear();
            fixture.RepuestosConsumidos.Clear();
            fixture.RepuestosPendientes.Clear();
            orden.RepuestosUtilizados = null!;
            EstadoOrden(orden, 6, EstadosOrden.EnEsperaDeRepuesto);

            const string reanudar = "api/OrdenesMantenimiento/13/reanudar";
            await Post(reanudar, 401, null, "AUTENTICACION_REQUERIDA");
            await Post(reanudar, 403, administrador, "ACCESO_DENEGADO");
            await Post(reanudar, 403, solicitante, "ACCESO_DENEGADO");
            await Post("api/OrdenesMantenimiento/999999/reanudar", 404, coordinador, "NO_ENCONTRADO");

            EstadoOrden(orden, 5, EstadosOrden.Aprobada);
            await Post(reanudar, 409, coordinador, "TRANSICION_INVALIDA");
            EstadoOrden(orden, 6, EstadosOrden.EnEsperaDeRepuesto);
            await Post(reanudar, 409, coordinador, "SIN_REPUESTOS_PENDIENTES");

            var repuestoA = CrearRepuesto(20, "REP-020", 6m, 50m);
            var repuestoB = CrearRepuesto(21, "REP-021", 1m, 20m);
            fixture.RepuestosPendientes.AddRange(
            [
                new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = 1, IdOrdenMantenimiento = 13, IdRepuesto = 20,
                    CantidadPendiente = 3m, Estado = "Pendiente", Repuesto = repuestoA
                },
                new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = 2, IdOrdenMantenimiento = 13, IdRepuesto = 20,
                    CantidadPendiente = 2m, Estado = "Pendiente", Repuesto = repuestoA
                },
                new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = 3, IdOrdenMantenimiento = 13, IdRepuesto = 21,
                    CantidadPendiente = 2m, Estado = "Pendiente", Repuesto = repuestoB
                }
            ]);

            await Post(reanudar, 409, coordinador, "STOCK_INSUFICIENTE");
            check(repuestoA.StockActual == 6m && repuestoB.StockActual == 1m
                && fixture.RepuestosPendientes.All(item => item.Estado == "Pendiente")
                && fixture.RepuestosConsumidos.Count == 0
                && fixture.HistorialOrdenes.Count == 0
                && orden.EstadoOrden.Nombre == EstadosOrden.EnEsperaDeRepuesto,
                "La reanudación sin stock modificó parcialmente la orden o el inventario.");

            repuestoB.StockActual = 3m;
            var reanudada = (await Post(reanudar, 200, coordinador)).GetProperty("data");
            check(reanudada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.EnEjecucion,
                "Reanudar no cambió la orden a En Ejecución.");
            check(reanudada.GetProperty("accionesDisponibles").EnumerateArray().Select(item => item.GetString())
                    .SequenceEqual([AccionesOrden.Completar, AccionesOrden.Cancelar]),
                "Reanudar devolvió acciones incorrectas.");
            check(repuestoA.StockActual == 1m && repuestoB.StockActual == 1m
                && fixture.RepuestosPendientes.All(item => item.Estado == "Atendido")
                && fixture.RepuestosConsumidos.Count == 3
                && fixture.RepuestosConsumidos.Sum(item => item.Subtotal) == 290m
                && orden.RepuestosUtilizados.DetallesRepuestoOrden.Sum(item => item.Subtotal) == 290m,
                "Reanudar no consumió conjuntamente todos los pendientes.");
            check(fixture.HistorialOrdenes.Count == 1
                && fixture.HistorialOrdenes[0].IdEstadoAnterior == 6
                && fixture.HistorialOrdenes[0].IdEstadoNuevo == 3
                && fixture.HistorialOrdenes[0].IdUsuario == 2
                && fixture.HistorialOrdenes[0].FechaCambio.Kind == DateTimeKind.Utc,
                "Reanudar no registró correctamente el historial.");
            await Post(reanudar, 409, coordinador, "TRANSICION_INVALIDA");

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.ReanudarAsync(0, 2, RolesOrden.CoordinadorTecnico)).Status == 400,
                "Application aceptó reanudar una orden con id inválido.");
        }
        finally
        {
            orden.IdEstadoOrden = idEstadoOriginal;
            orden.EstadoOrden = estadoOriginal;
            orden.RepuestosUtilizados = usadosOriginales;
            fixture.HistorialOrdenes.Clear();
            fixture.RepuestosConsumidos.Clear();
            fixture.RepuestosPendientes.Clear();
        }
    }
}
