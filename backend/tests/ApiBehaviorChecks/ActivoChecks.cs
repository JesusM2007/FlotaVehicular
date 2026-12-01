using System.Net.Http.Json;
using System.Text.Json;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;

public static class ActivoChecks
{
    public static async Task RunAsync(HttpClient client, IServiceProvider services, string imageDirectory, Action<bool, string> check)
    {
        FakeActivoRepository.Enabled = true;
        FakeActivoRepository.Data.Clear();

        async Task<JsonElement> Send(HttpMethod method, string path, object? payload, int status)
        {
            using var request = new HttpRequestMessage(method, path);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"{method} {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Activos: status inconsistente");
            return body;
        }

        var input = new ActivoCreateDto { Codigo = "VEH-901", Nombre = "Pickup de prueba", Descripcion = "Vehículo de prueba",
            IdCategoriaActivo = 1, FechaAdquisicion = DateTime.Today.AddYears(-3).AddDays(1), CostoReferencia = 100,
            Marca = "Toyota", Modelo = "Hilux", Placa = "TST-901", Vin = "8AJHA3CD4R1234901", Anio = 2023,
            TipoCombustible = "Diésel", Ubicacion = "Plantel", Criticidad = "Alta", IntervaloMantenimientoKilometros = 8000 };
        await Send(HttpMethod.Post, "api/Activos", input with { Codigo = "sin-formato" }, 400);
        var created = await Send(HttpMethod.Post, "api/Activos", input, 201);
        var id = created.GetProperty("data").GetProperty("idActivo").GetInt32();
        var path = $"api/Activos/{id}";
        var data = created.GetProperty("data");
        check(data.GetProperty("placa").GetString() == "TST-901" && data.GetProperty("vin").GetString() == "8AJHA3CD4R1234901",
            "El detalle no devuelve placa y VIN del vehículo");
        check(data.GetProperty("antiguedadAnios").GetInt32() == 2, "Antigüedad antes del aniversario incorrecta");
        check(data.GetProperty("categoria").GetProperty("intervaloMantenimientoKilometros").GetDecimal() == 250, "Se confundió el intervalo del activo con el de la categoría");
        check(data.GetProperty("cantidadOrdenes").GetInt32() == 0, "Un activo sin órdenes debe tener conteo cero");
        check(MapsterConfig.AntiguedadAnios(DateTime.Today.AddYears(-3)) == 3, "Antigüedad en el aniversario incorrecta");
        check(MapsterConfig.AntiguedadAnios(DateTime.Today.AddDays(1)) == 0, "Antigüedad futura negativa");

        var lecturasPath = path + "/lecturas";
        await Send(HttpMethod.Post, lecturasPath, new { }, 400);
        await Send(HttpMethod.Post, lecturasPath, new { kilometrajeAcumulado = -1 }, 400);
        await Send(HttpMethod.Post, lecturasPath, new { kilometrajeAcumulado = 5.123m }, 400);
        await Send(HttpMethod.Post, "api/Activos/999/lecturas", new { kilometrajeAcumulado = 5 }, 404);
        var primeraLectura = (await Send(HttpMethod.Post, lecturasPath,
            new { kilometrajeAcumulado = 1234.50m, fechaLectura = "2025-11-24", idUsuarioRegistro = 999 }, 201)).GetProperty("data");
        check(primeraLectura.GetProperty("fechaLectura").GetString() == "2025-11-24"
            && primeraLectura.GetProperty("idUsuarioRegistro").GetInt32() == 1,
            "Lecturas: se perdió la fecha o se aceptó un usuario de registro enviado en el body");
        await Send(HttpMethod.Post, lecturasPath,
            new { kilometrajeAcumulado = 1250m, fechaLectura = "2025-11-24" }, 201);
        await Send(HttpMethod.Post, lecturasPath,
            new { kilometrajeAcumulado = 1249m, fechaLectura = "2025-11-24" }, 400);
        await Send(HttpMethod.Post, lecturasPath,
            new { kilometrajeAcumulado = 1300m, fechaLectura = "2025-11-23" }, 400);
        var lecturas = await Send(HttpMethod.Get, lecturasPath + "?pageSize=1", null, 200);
        check(lecturas.GetProperty("totalRecords").GetInt32() == 2
            && lecturas.GetProperty("data")[0].GetProperty("kilometrajeAcumulado").GetDecimal() == 1250m,
            "Lecturas: la página no incluye la última lectura o el total correcto");

        await Send(HttpMethod.Put, path + "/estado", new { Estado = "Operativo" }, 400);
        await Send(HttpMethod.Put, path + "/estado", new { Estado = "En Mantenimiento" }, 400);
        await Send(HttpMethod.Put, path + "/estado", new { }, 400);
        await Send(HttpMethod.Put, "api/Activos/999/estado", new { Estado = "Fuera de Servicio" }, 404);
        var updated = await Send(HttpMethod.Put, path + "/estado",
            new { Estado = "Fuera de Servicio", Observacion = "Revisión requerida", IdUsuario = 99 }, 200);
        check(updated.GetProperty("data").GetProperty("nombreEstado").GetString() == "Fuera de Servicio", "El estado no se guardó");

        var activo = FakeActivoRepository.Data.Single();
        var cambio = activo.HistorialesEstadoActivo.Single();
        check(cambio.IdEstadoAnterior == 1 && cambio.IdEstadoNuevo == 3 && cambio.IdUsuario == 1
            && cambio.Observacion == "Revisión requerida" && cambio.IdOrdenMantenimiento is null,
            "El historial administrativo no registró la transición, la observación o el usuario autenticado.");
        check(activo.FechaRegistro is not null, "El vehículo nuevo debe conservar su fecha de registro.");
        await Send(HttpMethod.Put, path + "/estado", new { Estado = "Fuera de Servicio" }, 200);
        check(activo.HistorialesEstadoActivo.Count == 1, "Un cambio repetido generó otro evento.");
        activo.OrdenesMantenimiento.Add(new OrdenMantenimiento { IdOrdenMantenimiento = 1, IdActivo = id, Codigo = "ORD-001",
            FechaSolicitud = DateTime.Today.AddDays(-2), Prioridad = "Alta", TipoMantenimiento = new TipoMantenimiento { Nombre = "Preventivo" },
            EstadoOrden = new EstadoOrden { Nombre = "Solicitada" } });
        foreach (var estado in new[] { "Fuera de Servicio", "Dado de Baja" })
            await Send(HttpMethod.Put, path + "/estado", new { Estado = estado }, 409);
        await Send(HttpMethod.Delete, path, null, 409);
        check(!activo.Eliminado && activo.IdEstadoActivo == 3, "Una operación bloqueada modificó el activo");
        data = (await Send(HttpMethod.Get, path, null, 200)).GetProperty("data");
        check(data.GetProperty("cantidadOrdenes").GetInt32() == 1, "Conteo de órdenes del detalle incorrecto");
        var order = data.GetProperty("ordenes")[0];
        check(order.GetProperty("codigo").GetString() == "ORD-001" && order.GetProperty("tipoMantenimiento").GetString() == "Preventivo"
            && order.GetProperty("prioridad").GetString() == "Alta" && order.GetProperty("estado").GetString() == "Solicitada", "Resumen de órdenes incompleto");
        foreach (var listPath in new[] { "api/Activos", "api/Activos/by-categoria-activo/1", "api/Activos/by-estado-activo/3" })
        {
            var list = (await Send(HttpMethod.Get, listPath, null, 200)).GetProperty("data");
            check(list.GetArrayLength() == 1 && list[0].GetProperty("cantidadOrdenes").GetInt32() == 1, "Listado filtrado sin conteo");
            check(list[0].GetProperty("antiguedadAnios").GetInt32() == 2, "Listado sin antigüedad");
        }

        var vehiculos = FakeActivoRepository.Data;
        vehiculos.Add(activo with { IdActivo = id + 1, IdCategoriaActivo = 2, IdEstadoActivo = 3 });
        vehiculos.Add(activo with { IdActivo = id + 2, IdCategoriaActivo = 1, IdEstadoActivo = 1 });
        vehiculos.Add(activo with { IdActivo = id + 3, IdCategoriaActivo = 1, IdEstadoActivo = 3 });
        vehiculos.Add(activo with { IdActivo = id + 4, IdCategoriaActivo = 1, IdEstadoActivo = 3, Eliminado = true });
        try
        {
            const string filtros = "?idCategoriaActivo=1&idEstadoActivo=3";
            var paginados = await Send(HttpMethod.Get, "api/Activos/pagination/2/1" + filtros, null, 200);
            check(paginados.GetProperty("totalRecords").GetInt32() == 2
                && paginados.GetProperty("totalPages").GetInt32() == 2
                && paginados.GetProperty("data")[0].GetProperty("idActivo").GetInt32() == id + 3,
                "Activos: ambos filtros deben aplicarse antes de contar y paginar.");
            var fueraDeRango = await Send(HttpMethod.Get, "api/Activos/pagination/3/1" + filtros, null, 200);
            check(fueraDeRango.GetProperty("data").GetArrayLength() == 0
                && fueraDeRango.GetProperty("totalRecords").GetInt32() == 2, "Activos: total incorrecto fuera de rango.");
            foreach (var filtro in new[] { "?idCategoriaActivo=0", "?idEstadoActivo=-1", "?idEstadoActivo=invalido" })
                await Send(HttpMethod.Get, "api/Activos/pagination/1/10" + filtro, null, 400);
            var categorias = (await Send(HttpMethod.Get, "api/Activos/categorias", null, 200)).GetProperty("data");
            check(categorias.GetArrayLength() == 2, "Activos: el filtro debe listar categorías sin duplicados.");
        }
        finally
        {
            vehiculos.RemoveRange(1, 4);
        }

        activo.OrdenesMantenimiento.First().EstadoOrden.Nombre = EstadosOrden.Completada;
        await Send(HttpMethod.Put, path + "/estado", new { Estado = "Dado de Baja" }, 200);
        check(!activo.Eliminado && activo.FechaBaja is null && activo.IdEstadoActivo == 4, "El cambio administrativo ejecutó una baja lógica");
        await Send(HttpMethod.Delete, path, null, 409);

        var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAusB9Wl6pV8AAAAASUVORK5CYII=");
        async Task<JsonElement> Upload(string uploadPath, byte[] bytes, string fileName, int status, bool includeFile = true)
        {
            using var content = new MultipartFormDataContent();
            if (includeFile) content.Add(new ByteArrayContent(bytes), "file", fileName);
            using var response = await client.PostAsync(uploadPath, content);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Upload {fileName}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Imagen: contrato de error inconsistente");
            return body;
        }
        await Upload(path + "/image", png, "imagen.exe", 400);
        await Upload(path + "/image", [], "vacia.png", 400);
        await Upload(path + "/image", new byte[ActivoService.MaxImageSize + 1], "grande.png", 400);
        await Upload(path + "/image", png, "imagen.png", 400, false);
        await Upload("api/Activos/999/image", png, "imagen.png", 404);
        check(Directory.GetFiles(imageDirectory).Length == 0, "Una carga inválida escribió archivos");
        var upload = await Upload(path + "/image", png, "../../imagen.PNG", 200);
        var url = upload.GetProperty("data").GetString()!;
        check(url.StartsWith(ActivoService.ActivoImagesUrl) && Guid.TryParse(Path.GetFileNameWithoutExtension(url), out _), "Nombre de archivo controlado por el cliente");
        check((await client.GetByteArrayAsync(url)).SequenceEqual(png), "La imagen no es accesible por la URL pública");
        check(File.Exists(Path.Combine(imageDirectory, Path.GetFileName(url))), "La imagen no se guardó");

        // PUT de datos conserva la imagen administrada por el endpoint dedicado.
        updated = await Send(HttpMethod.Put, path, input with { Nombre = "Pickup actualizada" }, 200);
        check(updated.GetProperty("data").GetProperty("imagenUrl").GetString() == url, "Editar datos borró la imagen");
        activo = FakeActivoRepository.Data.Single();
        var replacement = (await Upload(path + "/image", png, "segunda.png", 200)).GetProperty("data").GetString()!;
        check(replacement != url && !File.Exists(Path.Combine(imageDirectory, Path.GetFileName(url))) && Directory.GetFiles(imageDirectory).Length == 1,
            "El reemplazo no eliminó únicamente la imagen anterior");
        FakeActivoRepository.FailSave = true;
        try { await Upload(path + "/image", png, "fallida.png", 500); }
        finally { FakeActivoRepository.FailSave = false; }
        check(activo.ImagenUrl == replacement && Directory.GetFiles(imageDirectory).Length == 1, "El fallo de persistencia perdió la imagen o dejó un archivo huérfano");

        using (var scope = services.CreateScope())
        {
            var storage = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
            using var stream = new MemoryStream(png);
            try
            {
                await storage.SaveAsync(stream, "cancelada.png", new CancellationToken(true));
                check(false, "La escritura cancelada debía fallar");
            }
            catch (OperationCanceledException) { check(!File.Exists(Path.Combine(imageDirectory, "cancelada.png")), "Una escritura cancelada dejó un archivo parcial"); }
        }
        activo.OrdenesMantenimiento.Clear();
        await Send(HttpMethod.Delete, path, null, 200);
        check(activo.Eliminado && activo.FechaBaja is not null, "La baja lógica no se persistió");
        check(activo.HistorialesEstadoActivo.Last().IdEstadoNuevo == 4
            && activo.HistorialesEstadoActivo.Last().IdUsuario == 1, "La baja lógica no registró el usuario en el historial.");
        await Send(HttpMethod.Get, path, null, 404);
        await Send(HttpMethod.Delete, path, null, 404);
        await Send(HttpMethod.Put, path + "/estado", new { Estado = "Fuera de Servicio" }, 404);
        await Upload(path + "/image", png, "imagen.png", 404);
        check((await Send(HttpMethod.Get, "api/Activos", null, 200)).GetProperty("data").GetArrayLength() == 0, "El activo dado de baja sigue en el listado");
    }
}
