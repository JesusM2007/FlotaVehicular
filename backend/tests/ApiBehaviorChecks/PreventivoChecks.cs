using System.Net.Http.Headers;
using System.Text.Json;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;

public static class PreventivoChecks
{
    public static async Task RunAsync(HttpClient client, IJwtTokenService tokens, Action<bool, string> check)
    {
        Activo Vehiculo(int id, decimal? lectura, string estado = "Operativo") => new()
        {
            IdActivo = id, Codigo = $"VEH-{id}", Nombre = "Vehículo",
            EstadoActivo = new EstadoActivo { Nombre = estado }, KilometrajeUltimoPreventivo = 1000,
            CategoriaActivo = new CategoriaActivo { Nombre = "Liviano", IntervaloMantenimientoKilometros = 10000,
                MargenAvisoKilometros = 1000 },
            LecturasUsoActivo = lectura.HasValue ? [new LecturaUsoActivo { IdLecturaUsoActivo = 2,
                FechaLectura = new DateTime(2026, 11, 24), KilometrajeAcumulado = lectura.Value }] : []
        };
        var activo = Vehiculo(1, 9999);
        check(CalculadoraPreventivo.Evaluar(activo).EstadoPreventivo == "Al día", "Preventivo: antes del margen.");
        activo.LecturasUsoActivo.First().KilometrajeAcumulado = 10000;
        var resultado = CalculadoraPreventivo.Evaluar(activo);
        check(resultado.EstadoPreventivo == "Próximo" && resultado.PorcentajeConsumido == 90
            && resultado.KilometrajeAcumulado == 9000 && resultado.LecturaBase == 1000,
            "Preventivo: límite del margen o cálculo incorrecto.");
        activo.IntervaloMantenimientoKilometros = 9000;
        check(CalculadoraPreventivo.Evaluar(activo).EstadoPreventivo == "Vencido", "Preventivo: intervalo propio y límite 100%.");
        activo.IntervaloMantenimientoKilometros = -1;
        check(CalculadoraPreventivo.Evaluar(activo).IntervaloMantenimientoKilometros == 10000, "Preventivo: fallback inválido.");
        activo.LecturasUsoActivo.Add(new LecturaUsoActivo { IdLecturaUsoActivo = 1,
            FechaLectura = new DateTime(2026, 11, 24, 23, 0, 0), KilometrajeAcumulado = 5000 });
        activo.LecturasUsoActivo.Add(new LecturaUsoActivo { IdLecturaUsoActivo = 99,
            FechaLectura = new DateTime(2026, 11, 23), KilometrajeAcumulado = 4000 });
        check(CalculadoraPreventivo.Evaluar(activo).LecturaActual == 10000, "Preventivo: orden fecha e id de lectura.");
        activo.OrdenesMantenimiento = new[] { EstadosOrden.Completada, EstadosOrden.Rechazada, EstadosOrden.Cancelada,
            EstadosOrden.Solicitada, EstadosOrden.Diagnosticada, EstadosOrden.Aprobada,
            EstadosOrden.EnEjecucion, EstadosOrden.EnEsperaDeRepuesto }.Select((estado, id) => new OrdenMantenimiento
            { IdOrdenMantenimiento = id, Codigo = $"OM-{id}", EstadoOrden = new EstadoOrden { Nombre = estado },
                TipoMantenimiento = new TipoMantenimiento { Modalidad = "Preventivo" } }).ToList();
        foreach (var orden in activo.OrdenesMantenimiento)
        {
            var copia = activo with { OrdenesMantenimiento = [orden] };
            check(CalculadoraPreventivo.Evaluar(copia).TieneOrdenPreventivaAbierta == (orden.IdOrdenMantenimiento >= 3),
                "Preventivo: clasificación de orden abierta.");
        }
        activo.OrdenesMantenimiento.First().TipoMantenimiento.Modalidad = "Correctivo";
        check(CalculadoraPreventivo.Evaluar(activo).CodigoOrdenPreventivaAbierta == "OM-7", "Preventivo: código de orden abierta.");
        var correctiva = activo.OrdenesMantenimiento.Last() with { TipoMantenimiento = new TipoMantenimiento { Modalidad = "Correctivo" } };
        check(!CalculadoraPreventivo.Evaluar(activo with { OrdenesMantenimiento = [correctiva] }).TieneOrdenPreventivaAbierta,
            "Preventivo: una correctiva abierta no es preventiva.");
        var sinLectura = CalculadoraPreventivo.Evaluar(Vehiculo(2, null));
        check(sinLectura.EstadoPreventivo == "Sin lecturas" && sinLectura.PorcentajeConsumido is null
            && sinLectura.KilometrajeAcumulado is null, "Preventivo: sin lecturas no equivale a cero.");
        var invalido = Vehiculo(3, 500);
        check(CalculadoraPreventivo.Evaluar(invalido).EstadoPreventivo == "Lectura inconsistente", "Preventivo: base mayor a lectura.");
        invalido.CategoriaActivo.IntervaloMantenimientoKilometros = 0;
        check(CalculadoraPreventivo.Evaluar(invalido).PorcentajeConsumido is null
            && CalculadoraPreventivo.Evaluar(invalido).EstadoPreventivo == "Sin intervalo válido", "Preventivo: división por cero.");
        var sinMargen = Vehiculo(8, 10999);
        sinMargen.CategoriaActivo.MargenAvisoKilometros = 0;
        check(CalculadoraPreventivo.Evaluar(sinMargen).EstadoPreventivo == "Al día", "Preventivo: margen cero.");

        var previousData = FakeActivoRepository.Data;
        var previousEnabled = FakeActivoRepository.Enabled;
        FakeActivoRepository.Enabled = true;
        FakeActivoRepository.Data = [activo, Vehiculo(2, 13000, "En Mantenimiento"), Vehiculo(3, null),
            Vehiculo(4, 2000), Vehiculo(5, 20000, "Fuera de Servicio"), Vehiculo(6, 20000, "Dado de Baja"),
            Vehiculo(7, 20000) with { Eliminado = true }];
        try
        {
            foreach (var role in new string?[] { null, "Administrador", "Coordinador/Técnico", "Solicitante/Consulta" })
            foreach (var evaluar in new[] { true, false })
            {
                using var request = new HttpRequestMessage(evaluar ? HttpMethod.Post : HttpMethod.Get,
                    "api/MantenimientoPreventivo/" + (evaluar ? "evaluar" : "alertas"));
                if (role is not null)
                {
                    var id = role == "Administrador" ? 1 : role == "Coordinador/Técnico" ? 2 : 3;
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.CreateToken(id, "test", "Test", role).Token);
                }
                using var response = await client.SendAsync(request);
                var expected = role is null ? 401 : role == "Solicitante/Consulta"
                    || (evaluar && role != "Administrador") ? 403 : 200;
                check((int)response.StatusCode == expected, $"Preventivo: permisos {role}, evaluar={evaluar}.");
                if (expected != 200) continue;
                var data = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("data");
                check(data.GetArrayLength() == 2 && data[0].GetProperty("estadoPreventivo").GetString() == "Vencido"
                    && data[1].GetProperty("estadoPreventivo").GetString() == "Próximo",
                    "Preventivo: la API debe devolver únicamente vehículos próximos o vencidos.");
                check(data[0].GetProperty("idActivo").GetInt32() == 2 && data[1].GetProperty("idActivo").GetInt32() == 1,
                    "Preventivo: orden descendente por porcentaje.");
                check(data[1].GetProperty("codigoOrdenPreventivaAbierta").GetString() == "OM-7", "Preventivo: contrato de orden abierta.");
                check(data[1].GetProperty("idOrdenPreventivaAbierta").GetInt32() == 7
                    && data[0].GetProperty("estadoActivo").GetString() == "En Mantenimiento",
                    "Preventivo: detalle de orden abierta y estado del vehículo.");
            }
            check(activo.KilometrajeUltimoPreventivo == 1000 && activo.OrdenesMantenimiento.Count == 8,
                "Preventivo: evaluar modificó el vehículo o sus órdenes.");
        }
        finally { FakeActivoRepository.Data = previousData; FakeActivoRepository.Enabled = previousEnabled; }
    }
}
