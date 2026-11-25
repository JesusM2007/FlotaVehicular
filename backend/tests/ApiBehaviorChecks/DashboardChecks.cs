using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class DashboardChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakeInventarioData inventario,
        IJwtTokenService tokens, Action<bool, string> check)
    {
        var fixture = (FakeReporteRepository)services.GetRequiredService<IReporteRepository>();
        var activosAnteriores = FakeActivoRepository.Data;
        var enabledAnterior = FakeActivoRepository.Enabled;
        var repuestosAnteriores = inventario.Repuestos.ToArray();
        var proveedoresAnteriores = inventario.Proveedores.ToArray();
        var relacionesAnteriores = inventario.Relaciones.ToArray();
        var eventosAnteriores = fixture.Eventos.ToArray();
        var writes = inventario.Writes;
        FakeActivoRepository.Enabled = true; FakeActivoRepository.Data = [];
        inventario.Repuestos.Clear(); inventario.Proveedores.Clear(); inventario.Relaciones.Clear(); fixture.Eventos.Clear();
        const string ruta = "api/Reportes/dashboard";
        async Task<JsonElement> Get(string query = "", int expected = 200, string? role = "Administrador")
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, ruta + query);
            if (role is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
                tokens.CreateToken(role == "Administrador" ? 1 : role == "Coordinador/Técnico" ? 2 : 3, "test", "Test", role).Token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == expected, $"Dashboard: {query}, esperado {expected}: {text}");
            var json = JsonDocument.Parse(text).RootElement.Clone();
            check(json.GetProperty("status").GetInt32() == expected, "Dashboard: contrato Result.");
            return expected == 200 ? json.GetProperty("data") : json;
        }
        void Orden(int id, string estado, DateTime fecha, int activo = 1) => fixture.Eventos.Add(
            new EventoHistorialActivoDto { TipoEvento = "OrdenMantenimiento", IdOrdenMantenimiento = id,
                IdActivo = activo, EstadoOrden = estado, FechaEvento = fecha, FechaSolicitud = fecha,
                FechaCierre = fecha.AddDays(10) });
        void Estados(JsonElement data, int total)
        {
            var estados = data.GetProperty("ordenesPorEstado").EnumerateArray().ToArray();
            check(estados.Length == 8 && estados.Select(e => e.GetProperty("nombre").GetString()).SequenceEqual(fixture.Estados),
                "Dashboard: faltan estados del catálogo.");
            check(estados.Select(e => e.GetProperty("idEstadoOrden").GetInt32()).SequenceEqual(Enumerable.Range(101, 8)),
                "Dashboard: no conserva los identificadores del catálogo.");
            check(data.GetProperty("totalOrdenes").GetInt32() == total
                && estados.Sum(e => e.GetProperty("cantidad").GetInt32()) == total, "Dashboard: conteos incorrectos.");
        }
        try
        {
            var callsSinPermiso = fixture.Calls;
            await Get(expected: 401, role: null);
            await Get(expected: 403, role: "Coordinador/Técnico");
            await Get(expected: 403, role: "Solicitante/Consulta");
            check(fixture.Calls == callsSinPermiso, "Dashboard: accedió a los conteos sin autorización.");
            var vacio = await Get(); Estados(vacio, 0);
            check(vacio.GetProperty("alertasPreventivo").GetArrayLength() == 0
                && vacio.GetProperty("alertasStockBajo").GetArrayLength() == 0, "Dashboard: alertas vacías.");
            for (var i = 1; i <= 12; i++)
                FakeActivoRepository.Data.Add(new Activo { IdActivo = i, Codigo = $"VEH-{i}", Nombre = $"Vehículo {i}",
                    EstadoActivo = new EstadoActivo { Nombre = i == 12 ? "En Mantenimiento" : "Operativo" },
                    CategoriaActivo = new CategoriaActivo { Nombre = "Livianos", IntervaloMantenimientoKilometros = 10000, MargenAvisoKilometros = 1000 },
                    LecturasUsoActivo = [new LecturaUsoActivo { KilometrajeAcumulado = 9000 + 500 * i }] });
            foreach (var estado in new[] { "Fuera de Servicio", "Dado de Baja", "Operativo" })
                FakeActivoRepository.Data.Add(FakeActivoRepository.Data[0] with { IdActivo = 90 + FakeActivoRepository.Data.Count,
                    EstadoActivo = new EstadoActivo { Nombre = estado }, LecturasUsoActivo = [] });
            inventario.Repuestos[1] = new Repuesto { IdRepuesto = 1, Codigo = "REP-1", Nombre = "Filtro", StockActual = 2.5m, StockMinimo = 5 };
            inventario.Repuestos[2] = new Repuesto { IdRepuesto = 2, Codigo = "REP-2", Nombre = "Aceite", StockActual = 0, StockMinimo = 3 };
            inventario.Repuestos[3] = new Repuesto { IdRepuesto = 3, Codigo = "REP-3", StockActual = 5, StockMinimo = 5 };
            inventario.Repuestos[4] = new Repuesto { IdRepuesto = 4, Codigo = "REP-4", StockActual = 6, StockMinimo = 5 };
            foreach (var (id, nombre, precio, dias) in new[] { (901, "Barato lento", 10m, 20), (902, "Equilibrado", 11m, 1), (903, "Costoso", 20m, 1) })
            {
                inventario.Proveedores[id] = new Proveedor { IdProveedor = id, Nombre = nombre };
                inventario.Relaciones.Add(new RepuestoProveedor { IdRepuesto = 1, IdProveedor = id, PrecioOfrecido = precio, TiempoEntregaDias = dias });
            }
            Orden(1, EstadosOrden.Solicitada, new DateTime(2026, 11, 24));
            Orden(2, EstadosOrden.Solicitada, new DateTime(2026, 11, 24, 23, 59, 59), 2);
            Orden(3, EstadosOrden.Completada, new DateTime(2026, 11, 23));
            Orden(4, EstadosOrden.Cancelada, new DateTime(2026, 11, 25));
            var actual = await Get(); Estados(actual, 4);
            check(actual.GetProperty("ordenesPorEstado").EnumerateArray()
                .Single(e => e.GetProperty("nombre").GetString() == EstadosOrden.Solicitada).GetProperty("cantidad").GetInt32() == 2,
                "Dashboard: agrupación de solicitudes incorrecta.");
            check(actual.GetProperty("ordenesPorEstado").EnumerateArray().Count(e => e.GetProperty("cantidad").GetInt32() == 0) == 5,
                "Dashboard: no mantiene los estados sin órdenes.");
            var preventivos = actual.GetProperty("alertasPreventivo").EnumerateArray().ToArray();
            check(preventivos.Length == 10 && preventivos[0].GetProperty("idActivo").GetInt32() == 12
                && preventivos[^1].GetProperty("idActivo").GetInt32() == 3, "Dashboard: top diez preventivos.");
            var stock = actual.GetProperty("alertasStockBajo");
            check(stock.GetArrayLength() == 2 && stock[0].GetProperty("cantidadFaltante").GetDecimal() == 2.5m, "Dashboard: stock estricto/faltante.");
            check(stock[0].GetProperty("proveedorRecomendado").GetProperty("idProveedor").GetInt32() == 902
                && stock[1].GetProperty("proveedorRecomendado").ValueKind == JsonValueKind.Null, "Dashboard: recomendación o proveedor inexistente.");
            using var scope = services.CreateScope();
            var activos = scope.ServiceProvider.GetRequiredService<IActivoService>();
            var evaluaciones = (await activos.EvaluarPreventivoAsync(true)).Data!.Take(10).ToArray();
            check(preventivos.Select(e => e.GetProperty("porcentajeConsumido").GetDecimal()).SequenceEqual(evaluaciones.Select(e => e.PorcentajeConsumido!.Value)),
                "Dashboard: no reutiliza los porcentajes de la evaluación existente.");
            foreach (var (query, total) in new[] { ("?fechaDesde=2026-11-24&fechaHasta=2026-11-24", 2),
                ("?fechaDesde=2026-11-25", 1), ("?fechaHasta=2026-11-23", 1), ("?fechaDesde=2027-01-01", 0), ("?fechaHasta=9999-12-31", 4) })
            {
                var data = await Get(query); Estados(data, total);
                check(data.GetProperty("alertasPreventivo").ToString() == actual.GetProperty("alertasPreventivo").ToString()
                    && data.GetProperty("alertasStockBajo").ToString() == stock.ToString(), "Dashboard: las fechas alteran las alertas actuales.");
            }
            var activosTop = FakeActivoRepository.Data;
            FakeActivoRepository.Data = activosTop.Take(1).ToList();
            check((await Get()).GetProperty("alertasPreventivo")[0].GetProperty("estadoPreventivo").GetString() == "Próximo",
                "Dashboard: excluyó un vehículo próximo.");
            FakeActivoRepository.Data = activosTop;
            foreach (var query in new[] { "?fechaDesde=incorrecta", "?fechaHasta=2026-02-30", "?fechaDesde=2026-12-01&fechaHasta=2026-11-01" })
            {
                var calls = fixture.Calls; await Get(query, 400);
                check(fixture.Calls == calls, "Dashboard: consultó órdenes con fechas inválidas.");
            }
            var service = scope.ServiceProvider.GetRequiredService<IReporteService>();
            check((await service.GetDashboardAsync(new DateOnly(2026, 12, 1), new DateOnly(2026, 11, 1))).Status == 400,
                "Dashboard: falta validar el período en Application.");
            check(inventario.Writes == writes && FakeActivoRepository.Data[0].KilometrajeUltimoPreventivo == 0,
                "Dashboard: una consulta modificó inventario o kilometraje base.");
        }
        finally
        {
            FakeActivoRepository.Data = activosAnteriores; FakeActivoRepository.Enabled = enabledAnterior;
            inventario.Repuestos.Clear(); foreach (var item in repuestosAnteriores) inventario.Repuestos.Add(item.Key, item.Value);
            inventario.Proveedores.Clear(); foreach (var item in proveedoresAnteriores) inventario.Proveedores.Add(item.Key, item.Value);
            inventario.Relaciones.Clear(); inventario.Relaciones.AddRange(relacionesAnteriores);
            fixture.Eventos.Clear(); fixture.Eventos.AddRange(eventosAnteriores);
        }
    }
}
