using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;
using P.Infraestructure.Interfaces;

public static class CicloPreventivoChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, IJwtTokenService tokens, Action<bool, string> check)
    {
        var fixture = (FakePreventivaRepository)services.GetRequiredService<IOrdenMantenimientoRepository>();
        var dataAnterior = FakeActivoRepository.Data;
        var activoEnabled = FakeActivoRepository.Enabled;
        var tipoAnterior = fixture.Tipo;
        fixture.PreventivoEnabled = true;
        using var scope = services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IOrdenMantenimientoService>();
        Activo Reset(decimal? lectura = 12000, string estado = "Operativo")
        {
            fixture.Vehiculo = new Activo { IdActivo = 1, Codigo = "VEH-1", Nombre = "Pickup",
                IdEstadoActivo = estado == "Operativo" ? 1 : 2, EstadoActivo = new EstadoActivo { Nombre = estado },
                CategoriaActivo = new CategoriaActivo { Nombre = "Livianos", IntervaloMantenimientoKilometros = 10000, MargenAvisoKilometros = 1000 },
                KilometrajeUltimoPreventivo = 1000,
                LecturasUsoActivo = lectura is null ? [] : [new LecturaUsoActivo { KilometrajeAcumulado = lectura.Value }] };
            fixture.Tipo = tipoAnterior;
            return fixture.Vehiculo;
        }
        Task<P.Domain.DTO.PatternResult.Result<OrdenMantenimientoDetailDto>> Generar()
            => service.GenerarPreventivaAsync(1, new() { IdTipoMantenimiento = 1 }, 1, RolesOrden.Administrador);
        async Task<JsonElement> Send(string path, int expected, string? role, object? body = null, bool get = false)
        {
            using var request = new HttpRequestMessage(get ? HttpMethod.Get : HttpMethod.Post, path);
            if (body is not null) request.Content = JsonContent.Create(body);
            if (role is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
                tokens.CreateToken(role == RolesOrden.Administrador ? 1 : role == RolesOrden.CoordinadorTecnico ? 2 : 3, "test", "Test", role).Token);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == expected, $"Ciclo preventivo: {path}, esperado {expected}: {text}");
            return JsonDocument.Parse(text).RootElement.Clone();
        }
        try
        {
            Reset();
            const string ruta = "api/MantenimientoPreventivo/1/ordenes";
            foreach (var (role, status) in new (string?, int)[] { (null, 401), ("Solicitante/Consulta", 403), (RolesOrden.CoordinadorTecnico, 403) })
                await Send(ruta, status, role, new { IdTipoMantenimiento = 1 });
            await Send(ruta, 400, RolesOrden.Administrador, new { IdTipoMantenimiento = 0 });
            var creada = (await Send(ruta, 201, RolesOrden.Administrador, new { IdTipoMantenimiento = 1 })).GetProperty("data");
            check(creada.GetProperty("prioridad").GetString() == "Alta"
                && creada.GetProperty("motivo").GetString()!.Contains("12000 km; intervalo consumido 110%"), "Preventivo: motivo/prioridad.");
            check(fixture.Vehiculo!.OrdenesMantenimiento.Single().IdUsuarioSolicitante == 1, "Preventivo: usuario JWT.");
            await Send(ruta, 409, RolesOrden.Administrador, new { IdTipoMantenimiento = 1 });
            foreach (var rol in new[] { RolesOrden.Administrador, "Solicitante/Consulta" })
            {
                var rechazada = await Send("api/OrdenesMantenimiento", 409, rol,
                    new { IdActivo = 1, IdTipoMantenimiento = 1, Motivo = "Solicitud preventiva por kilometraje", Prioridad = "Media" });
                check(rechazada.GetProperty("codigo").GetString() == "USE_FLUJO_PREVENTIVO"
                    && fixture.Vehiculo.OrdenesMantenimiento.Count == 1, "Preventivo: la ruta general permitió crear otra orden.");
            }
            Reset();
            var commits = fixture.Commits;
            var concurrentes = await Task.WhenAll(Generar(), Generar());
            check(concurrentes.Select(r => r.Status).Order().SequenceEqual(new[] { 201, 409 }), "Preventivo: duplicados concurrentes.");
            check(fixture.Vehiculo!.OrdenesMantenimiento.Count == 1, "Preventivo: segunda orden insertada.");
            check(fixture.Commits == commits + 1, "Preventivo: se confirmó una transacción rechazada.");
            foreach (var estado in new[] { "En Mantenimiento", "Fuera de Servicio", "Dado de Baja" })
            { Reset(12000, estado); check((await Generar()).Status == 409, "Preventivo: estado bloqueado."); }
            Reset().Eliminado = true;
            check((await Generar()).Status == 409, "Preventivo: baja lógica.");
            fixture.Vehiculo = null;
            check((await Generar()).Status == 404, "Preventivo: vehículo inexistente.");
            foreach (var lectura in new decimal?[] { null, 1500, 500 })
            { Reset(lectura); check((await Generar()).Status == 400, "Preventivo: evaluación no válida."); }
            Reset(); fixture.Tipo = tipoAnterior with { Modalidad = "Correctivo" };
            check((await Generar()).Status == 400, "Preventivo: modalidad incorrecta.");
            Reset(10000);
            check((await Generar()).Data!.Prioridad == "Media", "Preventivo: próximo debe sugerir Media.");

            foreach (var modalidad in new[] { "Preventivo", "Correctivo" })
            {
                var activo = Reset();
                await Generar();
                var orden = activo.OrdenesMantenimiento.Single();
                orden.TipoMantenimiento = tipoAnterior with { Modalidad = modalidad };
                orden.IdEstadoOrden = 3; orden.EstadoOrden = new EstadoOrden { Nombre = EstadosOrden.EnEjecucion };
                check((await service.CompletarAsync(13, 2, RolesOrden.CoordinadorTecnico)).Status == 409
                    && activo.KilometrajeUltimoPreventivo == 1000, "Preventivo: cierre rechazado cambió la base.");
                orden.OrdenTecnicos = [new OrdenTecnico { HorasTrabajadas = 1 }];
                if (modalidad == "Preventivo")
                {
                    activo.LecturasUsoActivo.Clear();
                    check((await service.CompletarAsync(13, 2, RolesOrden.CoordinadorTecnico)).Status == 400, "Preventivo: cierre sin lectura.");
                    activo.LecturasUsoActivo.Add(new LecturaUsoActivo { KilometrajeAcumulado = 12000 });
                    fixture.FallarCierre = true;
                    var fallo = false;
                    try { await service.CompletarAsync(13, 2, RolesOrden.CoordinadorTecnico); }
                    catch (InvalidOperationException) { fallo = true; }
                    finally { fixture.FallarCierre = false; }
                    check(fallo && activo.KilometrajeUltimoPreventivo == 1000, "Preventivo: fallo de persistencia cambió la base.");
                }
                check((await service.CompletarAsync(13, 2, RolesOrden.CoordinadorTecnico)).IsSuccess, "Preventivo: cierre válido.");
                check(activo.KilometrajeUltimoPreventivo == (modalidad == "Preventivo" ? 12000 : 1000), "Preventivo: base según modalidad.");
                var evaluacion = CalculadoraPreventivo.Evaluar(activo);
                check(evaluacion.PorcentajeConsumido == (modalidad == "Preventivo" ? 0 : 110), "Preventivo: nueva evaluación.");
                FakeActivoRepository.Enabled = true; FakeActivoRepository.Data = [activo];
                var listado = (await Send("api/Activos", 200, RolesOrden.Administrador, get: true)).GetProperty("data")[0];
                var detalle = (await Send("api/Activos/1", 200, RolesOrden.Administrador, get: true)).GetProperty("data");
                foreach (var campo in new[] { "lecturaActual", "kilometrajeAcumulado", "intervaloMantenimientoKilometros", "porcentajeConsumido", "estadoPreventivo" })
                    check(listado.GetProperty(campo).ToString() == detalle.GetProperty(campo).ToString(),
                        $"Preventivo: listado/detalle difieren en {campo}: {listado.GetProperty(campo)} / {detalle.GetProperty(campo)}.");
            }
        }
        finally
        {
            fixture.PreventivoEnabled = false; fixture.FallarCierre = false; fixture.Tipo = tipoAnterior;
            FakeActivoRepository.Data = dataAnterior; FakeActivoRepository.Enabled = activoEnabled;
        }
    }
}
