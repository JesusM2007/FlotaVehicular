using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;

public static class RepuestoChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakeInventarioData fixture, Action<bool, string> check)
    {
        async Task<JsonElement> Send(HttpMethod method, string path, object? payload, int status)
        {
            using var request = new HttpRequestMessage(method, path);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"{method} {path}: esperaba {status}; recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Inventario: status inconsistente.");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Inventario: falta traceId.");
            if (status == 400) check(body.GetProperty("errores").EnumerateObject().Any(), "Inventario: faltan errores por campo.");
            if (status == 201)
            {
                check(response.Headers.Location is not null, "Inventario: falta Location.");
                using var read = await client.GetAsync(response.Headers.Location);
                check(read.IsSuccessStatusCode, "Inventario: Location no recupera el recurso.");
            }
            return body;
        }

        var input = new RepuestoCreateDto { Codigo = " REP-001 ", Nombre = " Pastilla de freno ", Descripcion = "Pastilla de freno automotriz",
            UnidadMedida = "Unidad", StockActual = 2, StockMinimo = 5 };
        await Send(HttpMethod.Post, "api/Repuestos", new { }, 400);
        await Send(HttpMethod.Post, "api/Repuestos", input with { StockActual = -1 }, 400);
        await Send(HttpMethod.Post, "api/Repuestos", input with { StockMinimo = -1 }, 400);
        await Send(HttpMethod.Post, "api/Repuestos", input with { UnidadMedida = " " }, 400);
        await Send(HttpMethod.Post, "api/Repuestos", input with { StockActual = null }, 400);
        await Send(HttpMethod.Post, "api/Repuestos", input with { StockMinimo = null }, 400);
        var created = await Send(HttpMethod.Post, "api/Repuestos", input, 201);
        var id = created.GetProperty("data").GetProperty("idRepuesto").GetInt32();
        check(created.GetProperty("data").GetProperty("codigo").GetString() == "REP-001", "Repuesto: no normalizó el código.");
        check(created.GetProperty("data").GetProperty("stockStatus").GetString() == "StockBajo", "Repuesto: cálculo de stock bajo incorrecto.");
        await Send(HttpMethod.Post, "api/Repuestos", input, 409);
        await Send(HttpMethod.Put, "api/Repuestos/999", input, 404);
        await Send(HttpMethod.Put, $"api/Repuestos/{id}", input with { StockActual = -1 }, 400);
        var equal = await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-002", StockActual = 5 }, 201);
        var equalId = equal.GetProperty("data").GetProperty("idRepuesto").GetInt32();
        check(equal.GetProperty("data").GetProperty("stockStatus").GetString() == "Disponible", "Stock igual al mínimo no debe marcarse bajo.");
        await Send(HttpMethod.Put, $"api/Repuestos/{equalId}", input, 409);
        var above = await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-003", StockActual = 7 }, 201);
        var aboveId = above.GetProperty("data").GetProperty("idRepuesto").GetInt32();
        var zero = await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-004", StockActual = 0, StockMinimo = 1 }, 201);
        var zeroId = zero.GetProperty("data").GetProperty("idRepuesto").GetInt32();
        var low = await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200);
        check(low.GetProperty("data").GetArrayLength() == 2, "Stock bajo: incluyó el límite o existencias superiores.");
        check(low.GetProperty("data")[0].GetProperty("idRepuesto").GetInt32() == id && low.GetProperty("data")[1].GetProperty("idRepuesto").GetInt32() == zeroId,
            "Stock bajo: perdió repuesto agotado o el orden por código.");

        var supplier = new ProveedorCreateDto { Nombre = " Proveedor Automotriz ", Contacto = "Ventas", Telefono = "2298-7700",
            Correo = "ventas@example.com", Direccion = "Zona automotriz", CondicionesGenerales = "Crédito a 30 días" };
        await Send(HttpMethod.Post, "api/Proveedores", supplier with { Correo = "invalido" }, 400);
        await Send(HttpMethod.Post, "api/Proveedores", supplier with { Nombre = " " }, 400);
        var p1 = await Send(HttpMethod.Post, "api/Proveedores", supplier, 201);
        var p1Id = p1.GetProperty("data").GetProperty("idProveedor").GetInt32();
        var p2 = await Send(HttpMethod.Post, "api/Proveedores", supplier with { Nombre = "Proveedor Rápido" }, 201);
        var p2Id = p2.GetProperty("data").GetProperty("idProveedor").GetInt32();
        var p3 = await Send(HttpMethod.Post, "api/Proveedores", supplier with { Nombre = "Proveedor Equilibrado" }, 201);
        var p3Id = p3.GetProperty("data").GetProperty("idProveedor").GetInt32();
        await Send(HttpMethod.Put, "api/Proveedores/999", supplier, 404);
        await Send(HttpMethod.Put, $"api/Proveedores/{p1Id}", supplier with { Telefono = "" }, 400);

        var relation = new RepuestoProveedorCreateDto { IdProveedor = p1Id, PrecioOfrecido = 100, TiempoEntregaDias = 10, Descripcion = " Oferta original " };
        var path = $"api/Repuestos/{id}/proveedores";
        await Send(HttpMethod.Post, path, relation with { PrecioOfrecido = -1 }, 400);
        await Send(HttpMethod.Post, path, relation with { TiempoEntregaDias = -1 }, 400);
        await Send(HttpMethod.Post, path, relation with { PrecioOfrecido = null }, 400);
        await Send(HttpMethod.Post, path, relation with { TiempoEntregaDias = null }, 400);
        await Send(HttpMethod.Post, path, relation with { IdProveedor = 0 }, 400);
        await Send(HttpMethod.Post, path, relation with { IdProveedor = 999 }, 404);
        await Send(HttpMethod.Post, "api/Repuestos/999/proveedores", relation, 404);
        await Send(HttpMethod.Post, path, relation, 201);
        var writesBeforeDuplicate = fixture.Writes;
        await Send(HttpMethod.Post, path, relation, 409);
        check(fixture.Writes == writesBeforeDuplicate, "Asociación duplicada modificó el inventario.");
        await Send(HttpMethod.Post, path, relation with { IdProveedor = p2Id, PrecioOfrecido = 200, TiempoEntregaDias = 2 }, 201);
        await Send(HttpMethod.Post, path, relation with { IdProveedor = p3Id, PrecioOfrecido = 150, TiempoEntregaDias = 5 }, 201);
        var detail = await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 200);
        check(detail.GetProperty("data").GetProperty("proveedores").GetArrayLength() == 3, "Detalle sin proveedores anidados.");
        var nested = detail.GetProperty("data").GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == p1Id);
        check(nested.GetProperty("precioOfrecido").GetDecimal() == 100 && nested.GetProperty("tiempoEntregaDias").GetInt32() == 10,
            "Detalle perdió las condiciones particulares.");
        check(nested.GetProperty("descripcion").GetString() == "Oferta original", "Asociación no normalizó la descripción.");

        // Valores esperados calculados a mano: 40, 45 y 60, con pesos 60/40.
        var comparison = await Send(HttpMethod.Get, path + "/comparacion", null, 200);
        var ranking = comparison.GetProperty("data");
        check(ranking[0].GetProperty("idProveedor").GetInt32() == p1Id && ranking[0].GetProperty("puntaje").GetDecimal() == 40,
            "Comparación: no aplicó el precio y plazo de la primera oferta.");
        check(ranking[1].GetProperty("idProveedor").GetInt32() == p3Id && ranking[1].GetProperty("puntaje").GetDecimal() == 45,
            "Comparación: puntuación intermedia incorrecta.");
        check(ranking[2].GetProperty("idProveedor").GetInt32() == p2Id && ranking[2].GetProperty("puntaje").GetDecimal() == 60,
            "Comparación: no ponderó el costo de la oferta más rápida.");
        check(ranking[0].GetProperty("posicion").GetInt32() == 1 && ranking[2].GetProperty("posicion").GetInt32() == 3, "Comparación: posiciones incorrectas.");
        var noOffers = await Send(HttpMethod.Get, $"api/Repuestos/{aboveId}/proveedores/comparacion", null, 200);
        check(noOffers.GetProperty("data").GetArrayLength() == 0, "Comparación sin proveedores no devuelve [].");
        await Send(HttpMethod.Get, "api/Repuestos/999/proveedores/comparacion", null, 404);
        await Send(HttpMethod.Get, "api/Repuestos/0/proveedores/comparacion", null, 400);

        // Dos ofertas gratuitas y con el mismo plazo no deben dividir entre cero.
        await Send(HttpMethod.Post, $"api/Repuestos/{equalId}/proveedores", relation with { IdProveedor = p2Id, PrecioOfrecido = 0, TiempoEntregaDias = 0 }, 201);
        await Send(HttpMethod.Post, $"api/Repuestos/{equalId}/proveedores", relation with { PrecioOfrecido = 0, TiempoEntregaDias = 0 }, 201);
        var tied = await Send(HttpMethod.Get, $"api/Repuestos/{equalId}/proveedores/comparacion", null, 200);
        check(tied.GetProperty("data")[0].GetProperty("idProveedor").GetInt32() == p1Id
            && tied.GetProperty("data")[0].GetProperty("puntaje").GetDecimal() == 0
            && tied.GetProperty("data")[1].GetProperty("puntaje").GetDecimal() == 0, "Comparación: empate o normalización de cero incorrectos.");

        var conditions = new RepuestoProveedorUpdateDto { PrecioOfrecido = 250, TiempoEntregaDias = 8, Descripcion = "Oferta actualizada" };
        await Send(HttpMethod.Put, path + $"/{p1Id}", conditions with { PrecioOfrecido = -1 }, 400);
        await Send(HttpMethod.Put, path + $"/{p1Id}", conditions with { TiempoEntregaDias = -1 }, 400);
        await Send(HttpMethod.Put, path + "/999", conditions, 404);
        await Send(HttpMethod.Put, "api/Repuestos/999/proveedores/1", conditions, 404);
        await Send(HttpMethod.Put, path + $"/{p1Id}", conditions, 200);
        var edited = await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 200);
        check(edited.GetProperty("data").GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == p1Id)
            .GetProperty("precioOfrecido").GetDecimal() == 250, "PUT condiciones no quedó guardado.");
        var unchangedOther = await Send(HttpMethod.Get, $"api/Repuestos/{equalId}", null, 200);
        check(unchangedOther.GetProperty("data").GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == p1Id)
            .GetProperty("precioOfrecido").GetDecimal() == 0, "PUT condiciones alteró el precio de otro repuesto.");
        var supplierBeforeEdit = await Send(HttpMethod.Get, $"api/Proveedores/{p1Id}", null, 200);
        check(supplierBeforeEdit.GetProperty("data").GetProperty("condicionesGenerales").GetString() == "Crédito a 30 días", "PUT vínculo alteró condiciones generales.");

        await Send(HttpMethod.Put, $"api/Proveedores/{p1Id}", supplier with { Nombre = "Proveedor Actualizado", CondicionesGenerales = "Crédito a 60 días" }, 200);
        var withRenamedProvider = await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 200);
        var renamed = withRenamedProvider.GetProperty("data").GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == p1Id);
        check(renamed.GetProperty("nombreProveedor").GetString() == "Proveedor Actualizado" && renamed.GetProperty("precioOfrecido").GetDecimal() == 250,
            "PUT proveedor perdió relaciones o condiciones particulares.");
        await Send(HttpMethod.Put, $"api/Repuestos/{id}", input with { StockActual = 9 }, 200);
        var afterStockEdit = await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 200);
        check(afterStockEdit.GetProperty("data").GetProperty("proveedores").GetArrayLength() == 3
            && afterStockEdit.GetProperty("data").GetProperty("stockStatus").GetString() == "Disponible", "PUT repuesto perdió proveedores o no recalculó stock.");
        var lowAfter = await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200);
        check(lowAfter.GetProperty("data").GetArrayLength() == 1, "Stock bajo no refleja el stock actualizado.");

        fixture.ConUsos.Add(id);
        await Send(HttpMethod.Delete, $"api/Repuestos/{id}", null, 409);
        fixture.ConUsos.Remove(id);
        fixture.ConPendientes.Add(id);
        await Send(HttpMethod.Delete, $"api/Repuestos/{id}", null, 409);
        fixture.ConPendientes.Remove(id);
        await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 200);
        await Send(HttpMethod.Delete, $"api/Repuestos/{id}", null, 200);
        await Send(HttpMethod.Get, $"api/Repuestos/{id}", null, 404);
        check(fixture.Relaciones.All(r => r.IdRepuesto != id), "DELETE repuesto dejó vínculos huérfanos.");
        await Send(HttpMethod.Get, $"api/Proveedores/{p1Id}", null, 200);
        await Send(HttpMethod.Delete, $"api/Repuestos/{id}", null, 404);

        await Send(HttpMethod.Delete, $"api/Proveedores/{p1Id}", null, 200);
        await Send(HttpMethod.Get, $"api/Proveedores/{p1Id}", null, 404);
        var survivingRepuesto = await Send(HttpMethod.Get, $"api/Repuestos/{equalId}", null, 200);
        check(survivingRepuesto.GetProperty("data").GetProperty("proveedores").GetArrayLength() == 1, "DELETE proveedor afectó otros proveedores o eliminó el repuesto.");
        check(fixture.Relaciones.All(r => r.IdProveedor != p1Id), "DELETE proveedor dejó vínculos huérfanos.");
        await Send(HttpMethod.Delete, $"api/Proveedores/{p1Id}", null, 404);
        await Send(HttpMethod.Delete, "api/Proveedores/0", null, 400);

        using var scope = services.CreateScope();
        var repuestos = scope.ServiceProvider.GetRequiredService<IRepuestoService>();
        var writes = fixture.Writes;
        var invalidCreate = await repuestos.AddAsync(input with { Codigo = "DIRECTO", StockActual = -1 });
        check(invalidCreate.Status == 400 && fixture.Writes == writes, "Application permitió stock negativo o escribió un alta inválida.");
        var invalidUpdate = await repuestos.UpdateAsync(equalId, input with { StockMinimo = -1 });
        check(invalidUpdate.Status == 400 && fixture.Writes == writes, "Application permitió stock mínimo negativo.");
        var invalidConditions = await repuestos.ActualizarCondicionesAsync(equalId, p2Id, conditions with { PrecioOfrecido = -1 });
        check(invalidConditions.Status == 400 && fixture.Writes == writes, "Application permitió precio negativo.");
        var proveedores = scope.ServiceProvider.GetRequiredService<IProveedorService>();
        var invalidSupplier = await proveedores.AddAsync(supplier with { Correo = "no-es-correo" });
        check(invalidSupplier.Status == 400 && fixture.Writes == writes, "Application permitió correo inválido.");
    }
}
