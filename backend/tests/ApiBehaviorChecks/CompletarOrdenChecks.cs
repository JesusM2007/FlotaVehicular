using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class CompletarOrdenChecks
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
        var costoOriginal = orden.CostoTotal;
        var tecnicosOriginales = orden.OrdenTecnicos;
        var repuestosOriginales = orden.RepuestosUtilizados;
        var pendientesOriginales = orden.RepuestosPendientesOrden;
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
                $"Completar: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Completar: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()),
                "Completar: falta traceId.");
            if (codigo is not null)
                check(body.GetProperty("codigo").GetString() == codigo,
                    "Completar: código de error incorrecto.");
            return body;
        }

        async Task<JsonElement> Get(string path, int status, string token)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status,
                $"Costos abiertos: {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            return JsonDocument.Parse(text).RootElement.Clone();
        }

        static void EstadoOrden(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.IdEstadoOrden = id;
            orden.EstadoOrden = new EstadoOrden { IdEstadoOrden = id, Nombre = nombre };
        }

        static void EstadoActivo(OrdenMantenimiento orden, int id, string nombre)
        {
            orden.Activo.IdEstadoActivo = id;
            orden.Activo.EstadoActivo = new EstadoActivo { IdEstadoActivo = id, Nombre = nombre };
        }

        try
        {
            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = false;
            EstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            EstadoActivo(orden, 2, "En Mantenimiento");
            orden.FechaCierre = null;
            orden.CostoTotal = 0m;
            orden.OrdenTecnicos =
            [
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 7, HorasTrabajadas = 2m, TarifaHoraAplicada = 10m,
                    Tecnico = new Tecnico { IdTecnico = 7, NombreCompleto = "Técnico de prueba A" } },
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 8, HorasTrabajadas = 1.5m, TarifaHoraAplicada = 20m,
                    Tecnico = new Tecnico { IdTecnico = 8, NombreCompleto = "Técnico de prueba B" } }
            ];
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
                        IdRepuesto = 10,
                        Repuesto = new Repuesto { IdRepuesto = 10, Codigo = "REP-010", Nombre = "Repuesto de prueba", UnidadMedida = "Unidad" },
                        Cantidad = 1m,
                        CostoUnitarioAplicado = 75.25m
                    }
                ]
            };
            orden.RepuestosPendientesOrden = [];

            const string completar = "api/OrdenesMantenimiento/13/completar";
            await Post(completar, 401, null, "AUTENTICACION_REQUERIDA");
            await Post(completar, 403, administrador, "ACCESO_DENEGADO");
            await Post(completar, 403, solicitante, "ACCESO_DENEGADO");
            await Post("api/OrdenesMantenimiento/999999/completar", 404, coordinador, "NO_ENCONTRADO");

            orden.OrdenTecnicos =
            [
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 7, HorasTrabajadas = 0m, TarifaHoraAplicada = 10m }
            ];
            await Post(completar, 409, coordinador, "HORAS_REQUERIDAS");
            orden.OrdenTecnicos =
            [
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 7, HorasTrabajadas = 2m, TarifaHoraAplicada = 10m,
                    Tecnico = new Tecnico { IdTecnico = 7, NombreCompleto = "Técnico de prueba A" } },
                new OrdenTecnico { IdOrdenMantenimiento = 13, IdTecnico = 8, HorasTrabajadas = 1.5m, TarifaHoraAplicada = 20m,
                    Tecnico = new Tecnico { IdTecnico = 8, NombreCompleto = "Técnico de prueba B" } }
            ];
            orden.RepuestosPendientesOrden.Add(new RepuestoPendienteOrden
            {
                IdRepuestoPendienteOrden = 1,
                IdOrdenMantenimiento = 13,
                IdRepuesto = 10,
                CantidadPendiente = 1m,
                Estado = "Pendiente"
            });
            await Post(completar, 409, coordinador, "REPUESTOS_PENDIENTES");
            orden.RepuestosPendientesOrden.Clear();

            var abierta = (await Get("api/OrdenesMantenimiento/13", 200, coordinador)).GetProperty("data");
            check(abierta.GetProperty("cantidadTecnicos").GetInt32() == 2
                && abierta.GetProperty("totalHoras").GetDecimal() == 3.5m
                && abierta.GetProperty("costoManoObra").GetDecimal() == 50m
                && abierta.GetProperty("subtotalRepuestos").GetDecimal() == 75.25m
                && abierta.GetProperty("costoTotal").GetDecimal() == 125.25m
                && orden.CostoTotal == 0m,
                "El detalle abierto no calculó los costos o los persistió antes del cierre.");

            var completada = (await Post(completar, 200, coordinador)).GetProperty("data");
            check(completada.GetProperty("nombreEstadoOrden").GetString() == EstadosOrden.Completada
                && completada.GetProperty("estadoActivo").GetString() == "Operativo"
                && completada.GetProperty("accionesDisponibles").GetArrayLength() == 0,
                "Completar no cerró el flujo ni liberó el activo.");
            check(completada.GetProperty("costoTotal").GetDecimal() == 125.25m,
                "Completar no sumó mano de obra y repuestos.");
            check(orden.CostoTotal == 125.25m,
                "Completar no fijó el costo total en la orden cerrada.");
            check(completada.GetProperty("fechaCierre").GetDateTime().Kind == DateTimeKind.Utc,
                "Completar no registró FechaCierre en UTC.");
            check(fixture.HistorialOrdenes.Count == 1
                && fixture.HistorialOrdenes[0].IdEstadoAnterior == 3
                && fixture.HistorialOrdenes[0].IdEstadoNuevo == 4
                && fixture.HistorialOrdenes[0].IdUsuario == 2
                && fixture.HistorialOrdenes[0].FechaCambio.Kind == DateTimeKind.Utc,
                "Completar no registró correctamente el historial de la orden.");
            check(fixture.HistorialActivos.Count == 1
                && fixture.HistorialActivos[0].IdEstadoAnterior == 2
                && fixture.HistorialActivos[0].IdEstadoNuevo == 1
                && fixture.HistorialActivos[0].IdOrdenMantenimiento == 13,
                "Completar no registró el retorno del activo a Operativo.");
            await Post(completar, 409, coordinador, "TRANSICION_INVALIDA");

            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = true;
            EstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            EstadoActivo(orden, 2, "En Mantenimiento");
            orden.FechaCierre = null;
            var completadaConOtraOrden = (await Post(completar, 200, coordinador)).GetProperty("data");
            check(completadaConOtraOrden.GetProperty("estadoActivo").GetString() == "En Mantenimiento"
                && fixture.HistorialActivos.Count == 0,
                "Completar liberó el activo aunque existe otra orden activa.");

            fixture.ExisteOtraOrdenActiva = false;
            EstadoOrden(orden, 3, EstadosOrden.EnEjecucion);
            EstadoActivo(orden, 3, "Fuera de Servicio");
            orden.FechaCierre = null;
            var completadaAdministrativa = (await Post(completar, 200, coordinador)).GetProperty("data");
            check(completadaAdministrativa.GetProperty("estadoActivo").GetString() == "Fuera de Servicio",
                "Completar sobrescribió un estado administrativo del activo.");

            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
            check((await service.CompletarAsync(0, 2, RolesOrden.CoordinadorTecnico)).Status == 400,
                "Application aceptó completar una orden con id inválido.");
        }
        finally
        {
            orden.IdEstadoOrden = idEstadoOrdenOriginal;
            orden.EstadoOrden = estadoOrdenOriginal;
            orden.Activo.IdEstadoActivo = idEstadoActivoOriginal;
            orden.Activo.EstadoActivo = estadoActivoOriginal;
            orden.FechaCierre = fechaCierreOriginal;
            orden.CostoTotal = costoOriginal;
            orden.OrdenTecnicos = tecnicosOriginales;
            orden.RepuestosUtilizados = repuestosOriginales;
            orden.RepuestosPendientesOrden = pendientesOriginales;
            fixture.HistorialOrdenes.Clear();
            fixture.HistorialActivos.Clear();
            fixture.ExisteOtraOrdenActiva = false;
        }
    }
}
