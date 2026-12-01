using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Interfaces;
using P.Domain.DTO;

public static class RepuestosChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakeInventarioData fixture, Action<bool, string> check)
    {
        fixture.Repuestos.Clear();
        fixture.Proveedores.Clear();
        fixture.Relaciones.Clear();
        fixture.ConUsos.Clear();
        fixture.ConPendientes.Clear();
        async Task<JsonElement> Send(HttpMethod method, string path, object? payload, int status)
        {
            using var request = new HttpRequestMessage(method, path);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"{method} {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Repuestos: status inconsistente");
            check(!string.IsNullOrEmpty(body.GetProperty("traceId").GetString()), "Repuestos: falta traceId");
            if (status == 201)
            {
                check(response.Headers.Location is not null, "Creación sin Location");
                using var read = await client.GetAsync(response.Headers.Location);
                check(read.IsSuccessStatusCode, "Location no permite consultar el recurso");
            }
            return body;
        }

        var input = new RepuestoCreateDto { Codigo = " REP-001 ", Nombre = "Pastilla de freno", Descripcion = "Pastilla de freno automotriz", UnidadMedida = "Unidad", StockActual = 2.5m, StockMinimo = 5 };
        foreach (var invalid in new[] { input with { Codigo = " " }, input with { StockActual = -1 }, input with { StockMinimo = -1 }, input with { Nombre = new string('a', 101) } })
            await Send(HttpMethod.Post, "api/Repuestos", invalid, 400);
        var created = (await Send(HttpMethod.Post, "api/Repuestos", input, 201)).GetProperty("data");
        var rid = created.GetProperty("idRepuesto").GetInt32();
        var path = $"api/Repuestos/{rid}";
        check(created.GetProperty("codigo").GetString() == "REP-001" && created.GetProperty("cantidadProveedores").GetInt32() == 0, "Código o conteo inicial incorrectos");
        check(created.GetProperty("stockStatus").GetString() == "StockBajo" && created.GetProperty("cantidadFaltante").GetDecimal() == 2.5m, "Faltante fraccionario incorrecto");
        await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "rep-001" }, 409);
        var equalId = (await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-002", StockActual = 5 }, 201)).GetProperty("data").GetProperty("idRepuesto").GetInt32();
        var above = (await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-003", StockActual = 7 }, 201)).GetProperty("data");
        check(above.GetProperty("cantidadFaltante").GetDecimal() == 0 && above.GetProperty("stockStatus").GetString() == "Disponible", "El faltante no puede ser negativo");
        var low = (await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200)).GetProperty("data");
        check(low.GetArrayLength() == 1 && low[0].GetProperty("idRepuesto").GetInt32() == rid, "Stock igual o mayor al mínimo apareció en stock bajo");

        var extra = (await Send(HttpMethod.Post, "api/Repuestos", input with { Codigo = "REP-000" }, 201)).GetProperty("data");
        var pagina = await Send(HttpMethod.Get, "api/Repuestos/pagination/2/1?stockBajo=true", null, 200);
        check(pagina.GetProperty("totalRecords").GetInt32() == 2 && pagina.GetProperty("totalPages").GetInt32() == 2
            && pagina.GetProperty("data")[0].GetProperty("idRepuesto").GetInt32() == rid,
            "Stock bajo: el filtro debe aplicarse antes de contar y paginar por código.");
        var fueraDeRango = await Send(HttpMethod.Get, "api/Repuestos/pagination/3/1?stockBajo=true", null, 200);
        check(fueraDeRango.GetProperty("totalRecords").GetInt32() == 2 && fueraDeRango.GetProperty("data").GetArrayLength() == 0,
            "Stock bajo: una página fuera de rango debe conservar el total filtrado.");
        check((await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200)).GetProperty("data").GetArrayLength() == 2,
            "Stock bajo: la consulta de alertas debe devolver todos los resultados.");
        check((await Send(HttpMethod.Get, "api/Repuestos/pagination/1/1", null, 200)).GetProperty("totalRecords").GetInt32() == 4,
            "Repuestos: cambió el total cuando el filtro está desactivado.");
        await Send(HttpMethod.Get, "api/Repuestos/pagination/1/10?stockBajo=invalido", null, 400);
        await Send(HttpMethod.Get, "api/Repuestos/pagination/1/51?stockBajo=true", null, 400);
        await Send(HttpMethod.Delete, $"api/Repuestos/{extra.GetProperty("idRepuesto").GetInt32()}", null, 200);

        var provider = new ProveedorCreateDto { Nombre = " Suministros ", Contacto = "Laura", Telefono = "8888-7777", Correo = "laura@example.com", Direccion = "Zona automotriz", CondicionesGenerales = "Contado" };
        await Send(HttpMethod.Post, "api/Proveedores", provider with { Correo = "invalido" }, 400);
        await Send(HttpMethod.Post, "api/Proveedores", provider with { CondicionesGenerales = " " }, 400);
        var pid = (await Send(HttpMethod.Post, "api/Proveedores", provider, 201)).GetProperty("data").GetProperty("idProveedor").GetInt32();
        // El modelo no exige que el nombre del proveedor sea único.
        var otherPid = (await Send(HttpMethod.Post, "api/Proveedores", provider, 201)).GetProperty("data").GetProperty("idProveedor").GetInt32();
        var link = new RepuestoProveedorCreateDto { IdProveedor = pid, PrecioOfrecido = 15.75m, TiempoEntregaDias = 2 };
        foreach (var invalid in new[] { link with { IdProveedor = 0 }, link with { PrecioOfrecido = -1 }, link with { TiempoEntregaDias = -1 }, link with { Descripcion = new string('a', 501) } })
            await Send(HttpMethod.Post, path + "/proveedores", invalid, 400);
        await Send(HttpMethod.Post, "api/Repuestos/999/proveedores", link, 404);
        await Send(HttpMethod.Post, path + "/proveedores", link with { IdProveedor = 999 }, 404);
        var linked = (await Send(HttpMethod.Post, path + "/proveedores", link, 201)).GetProperty("data");
        check(linked.GetProperty("cantidadProveedores").GetInt32() == 1 && linked.GetProperty("proveedores")[0].GetProperty("descripcion").GetString() == "", "La asociación omitió el conteo o dejó una descripción nula");
        await Send(HttpMethod.Post, path + "/proveedores", link, 409);
        await Send(HttpMethod.Post, path + "/proveedores", link with { IdProveedor = otherPid, PrecioOfrecido = 20 }, 201);
        await Send(HttpMethod.Post, $"api/Repuestos/{equalId}/proveedores", link, 201);
        low = (await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200)).GetProperty("data");
        check(low[0].GetProperty("cantidadProveedores").GetInt32() == 2, "Stock bajo sin conteo de proveedores");

        var conditions = new RepuestoProveedorUpdateDto { PrecioOfrecido = 12.25m, TiempoEntregaDias = 0, Descripcion = " Entrega inmediata " };
        await Send(HttpMethod.Put, path + $"/proveedores/{pid}", conditions with { PrecioOfrecido = -1 }, 400);
        await Send(HttpMethod.Put, path + $"/proveedores/{pid}", conditions with { TiempoEntregaDias = -1 }, 400);
        await Send(HttpMethod.Put, path + "/proveedores/999", conditions, 404);
        await Send(HttpMethod.Put, $"api/Repuestos/999/proveedores/{pid}", conditions, 404);
        linked = (await Send(HttpMethod.Put, path + $"/proveedores/{pid}", conditions, 200)).GetProperty("data");
        var updatedLink = linked.GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == pid);
        check(updatedLink.GetProperty("precioOfrecido").GetDecimal() == 12.25m && updatedLink.GetProperty("tiempoEntregaDias").GetInt32() == 0
            && updatedLink.GetProperty("descripcion").GetString() == "Entrega inmediata", "No se guardaron las condiciones");
        check(linked.GetProperty("proveedores").EnumerateArray().Single(p => p.GetProperty("idProveedor").GetInt32() == otherPid)
            .GetProperty("precioOfrecido").GetDecimal() == 20, "Se alteraron condiciones de otro proveedor");
        var detail = (await Send(HttpMethod.Get, $"api/Proveedores/{pid}", null, 200)).GetProperty("data");
        check(detail.GetProperty("repuestos").GetArrayLength() == 2, "Detalle inverso incompleto");
        var offered = detail.GetProperty("repuestos").EnumerateArray().Single(r => r.GetProperty("idRepuesto").GetInt32() == rid);
        check(offered.GetProperty("codigo").GetString() == "REP-001" && offered.GetProperty("nombre").GetString() == "Pastilla de freno"
            && offered.GetProperty("precioOfrecido").GetDecimal() == 12.25m, "Detalle inverso no refleja las condiciones");
        check(detail.GetProperty("repuestos").EnumerateArray().Single(r => r.GetProperty("idRepuesto").GetInt32() == equalId)
            .GetProperty("precioOfrecido").GetDecimal() == 15.75m, "Se modificaron condiciones de otro repuesto");

        var edit = new RepuestoUpdateDto { Codigo = "REP-001", Nombre = "Pastilla de freno nuevo", Descripcion = "Actualizado", UnidadMedida = "Unidad", StockActual = 5, StockMinimo = 5 };
        await Send(HttpMethod.Put, path, edit with { StockActual = -1 }, 400);
        await Send(HttpMethod.Put, path, edit with { StockMinimo = -1 }, 400);
        await Send(HttpMethod.Put, "api/Repuestos/999", edit, 404);
        await Send(HttpMethod.Put, $"api/Repuestos/{equalId}", edit, 409);
        linked = (await Send(HttpMethod.Put, path, edit, 200)).GetProperty("data");
        check(linked.GetProperty("nombre").GetString() == edit.Nombre && linked.GetProperty("cantidadProveedores").GetInt32() == 2
            && linked.GetProperty("cantidadFaltante").GetDecimal() == 0 && linked.GetProperty("stockStatus").GetString() == "Disponible", "Editar el repuesto perdió relaciones o calculó mal el mínimo");
        check((await Send(HttpMethod.Get, "api/Repuestos/stock-bajo", null, 200)).GetProperty("data").GetArrayLength() == 0, "Stock bajo sin coincidencias debe devolver []");
        var editProvider = new ProveedorUpdateDto { Nombre = "Proveedor actualizado", Contacto = "Laura", Telefono = "8888-7777", Correo = "laura@example.com", Direccion = "Nueva dirección", CondicionesGenerales = "Crédito" };
        await Send(HttpMethod.Put, "api/Proveedores/999", editProvider, 404);
        await Send(HttpMethod.Put, $"api/Proveedores/{pid}", editProvider with { Correo = "invalido" }, 400);
        detail = (await Send(HttpMethod.Put, $"api/Proveedores/{pid}", editProvider, 200)).GetProperty("data");
        check(detail.GetProperty("nombre").GetString() == editProvider.Nombre && detail.GetProperty("repuestos").GetArrayLength() == 2, "Editar proveedor perdió asociaciones");
        var list = (await Send(HttpMethod.Get, "api/Repuestos", null, 200)).GetProperty("data");
        check(list.EnumerateArray().Single(r => r.GetProperty("idRepuesto").GetInt32() == rid).GetProperty("cantidadProveedores").GetInt32() == 2, "Listado sin conteo de proveedores");
        await Send(HttpMethod.Delete, path, null, 200);
        await Send(HttpMethod.Delete, $"api/Proveedores/{pid}", null, 200);
        using var scope = services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IRepuestoService>();
        check((await service.AddAsync(new RepuestoCreateDto { StockActual = -1 })).Status == 400, "Servicio directo omitió validación de stock");
        check((await service.ActualizarCondicionesAsync(rid, pid, new RepuestoProveedorUpdateDto { PrecioOfrecido = conditions.PrecioOfrecido, TiempoEntregaDias = -1 })).Status == 400, "Servicio directo omitió validación de plazo");
    }
}
