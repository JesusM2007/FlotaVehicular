using System.Data.Common;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using P.Domain.MaintenanceOrders;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Implementation;

public static class SeguridadChecks
{
    public static async Task RunAsync(HttpClient client, ControllerActionDescriptor[] actions,
        IJwtTokenService tokens, string key, string issuer, string audience, Action<bool, string> check)
    {
        var admin = tokens.CreateToken(1, "admin", "Administrador", "Administrador").Token;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        var solicitante = tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token;
        var otro = tokens.CreateToken(4, "otro", "Otro solicitante", "Solicitante/Consulta").Token;
        var sinOrdenes = tokens.CreateToken(5, "sinordenes", "Sin órdenes", "Solicitante/Consulta").Token;

        async Task<JsonElement> Send(HttpMethod method, string path, int status, string? token = null, object? payload = null)
        {
            using var request = new HttpRequestMessage(method, path);
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (payload is not null) request.Content = JsonContent.Create(payload);
            using var response = await client.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            check((int)response.StatusCode == status, $"Seguridad: {method} {path}: esperaba {status}, recibió {response.StatusCode}: {text}");
            var body = JsonDocument.Parse(text).RootElement.Clone();
            check(body.GetProperty("status").GetInt32() == status, "Seguridad: status inconsistente");
            check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Seguridad: falta traceId");
            if (status == 401)
                check(response.Headers.WwwAuthenticate.Any(h => h.Scheme == "Bearer"), "Seguridad: falta challenge Bearer");
            if (status is 401 or 403)
                check(body.GetProperty("codigo").GetString() == (status == 401 ? "AUTENTICACION_REQUERIDA" : "ACCESO_DENEGADO"),
                    "Seguridad: código de error incorrecto");
            return body;
        }

        // Matriz HTTP para todas las acciones protegidas, incluidas rutas auxiliares.
        foreach (var action in actions.Where(a => a.MethodInfo.Name != "LoginAsync"))
        {
            var path = Regex.Replace(action.AttributeRouteInfo!.Template!, @"\{([^}:]+)(?::[^}]+)?\}", match =>
                match.Groups[1].Value switch { "pageNumber" => "1", "pageSize" => "10", "price" => "0", var id when id.StartsWith("id") => "999", _ => "prueba" });
            var method = new HttpMethod(action.MethodInfo.GetCustomAttributes(true).OfType<HttpMethodAttribute>()
                .SelectMany(a => a.HttpMethods).Single());
            await Send(method, path, 401);
            var catalogoPrivado = action.ControllerName is "CategoriaActivo" or "Tecnico" or "Especialidad" or "Repuesto" or "Proveedor";
            if (catalogoPrivado || action.ControllerName == "Usuario"
                || (method != HttpMethod.Get && action.ControllerName == "Activo")
                || (action.ControllerName == "OrdenMantenimiento" && method == HttpMethod.Get
                    && action.MethodInfo.Name is not ("GetByIdAsync" or "GetMisSolicitudesAsync"
                        or "GetTecnicosAsignadosAsync" or "GetRepuestosAsync" or "GetHistorialAsync" or "BuscarAsync")))
                await Send(method, path, 403, solicitante);
            if (method == HttpMethod.Get && catalogoPrivado)
                await Send(method, path, action.MethodInfo.Name is "GetByIdAsync" or "CompararProveedoresAsync" ? 404 : 200, coordinador);
        }

        string SignedToken(string? sub, DateTime? expires = null, string? signingKey = null)
        {
            var claims = new List<Claim> { new("role", "Solicitante/Consulta"), new("name", "prueba") };
            if (sub is not null) claims.Add(new Claim("sub", sub));
            return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims), Issuer = issuer, Audience = audience,
                IssuedAt = DateTime.UtcNow.AddHours(-2), NotBefore = DateTime.UtcNow.AddHours(-2),
                Expires = expires ?? DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey ?? key)), SecurityAlgorithms.HmacSha256)
            });
        }
        foreach (var invalidToken in new[] { "token-invalido", SignedToken("3", DateTime.UtcNow.AddMinutes(-1)),
            SignedToken("3", signingKey: new string('x', 64)), SignedToken(null), SignedToken("abc"), SignedToken("0"), SignedToken("-1"), SignedToken("2147483648") })
        {
            foreach (var path in new[] { "api/Activos/1", "api/OrdenesMantenimiento/13", "api/OrdenesMantenimiento/mis-solicitudes", "api/Auth/me" })
                await Send(HttpMethod.Get, path, 401, invalidToken);
            await Send(HttpMethod.Post, "api/OrdenesMantenimiento", 401, invalidToken, new { });
        }
        await Send(HttpMethod.Get, "api/Activos/1", 403, tokens.CreateToken(3, "legado", "Rol anterior", "Técnico").Token);

        var created = await Send(HttpMethod.Post, "api/OrdenesMantenimiento", 201, solicitante, new
        {
            IdActivo = 1, IdTipoMantenimiento = 1, Motivo = "Verificación de propietario de la solicitud", Prioridad = "Alta", IdUsuarioSolicitante = 4
        });
        var orden = created.GetProperty("data");
        check(orden.GetProperty("idUsuarioSolicitante").GetInt32() == 3, "Seguridad: aceptó el propietario del body");
        var orderPath = $"api/OrdenesMantenimiento/{orden.GetProperty("idOrdenMantenimiento").GetInt32()}";
        foreach (var token in new[] { admin, coordinador, solicitante }) await Send(HttpMethod.Get, orderPath, 200, token);
        var forbidden = await Send(HttpMethod.Get, orderPath, 403, otro);
        check(!forbidden.TryGetProperty("data", out var deniedData) || deniedData.ValueKind == JsonValueKind.Null, "Seguridad: 403 expone la orden");
        await Send(HttpMethod.Get, "api/OrdenesMantenimiento/9999", 404, solicitante);

        var previousData = FakeActivoRepository.Data;
        var previousEnabled = FakeActivoRepository.Enabled;
        FakeActivoRepository.Enabled = true;
        FakeActivoRepository.Data = [new Activo
        {
            IdActivo = 1, Nombre = "Vehículo", IdCategoriaActivo = 1, IdEstadoActivo = 1,
            CategoriaActivo = new CategoriaActivo { Nombre = "Pickups" }, EstadoActivo = new EstadoActivo { Nombre = "Operativo" },
            OrdenesMantenimiento = [
                new OrdenMantenimiento { IdOrdenMantenimiento = 101, Codigo = "PROPIA", IdActivo = 1, IdUsuarioSolicitante = 3,
                    TipoMantenimiento = new TipoMantenimiento { Nombre = "Preventivo" }, EstadoOrden = new EstadoOrden { Nombre = "Solicitada" } },
                new OrdenMantenimiento { IdOrdenMantenimiento = 102, Codigo = "AJENA", IdActivo = 1, IdUsuarioSolicitante = 4,
                    TipoMantenimiento = new TipoMantenimiento { Nombre = "Correctivo" }, EstadoOrden = new EstadoOrden { Nombre = EstadosOrden.Completada } }]
        }];
        try
        {
            foreach (var (token, expected, codes) in new[] { (solicitante, 1, new[] { "PROPIA" }), (otro, 1, new[] { "AJENA" }),
                (sinOrdenes, 0, Array.Empty<string>()), (admin, 2, new[] { "PROPIA", "AJENA" }), (coordinador, 2, new[] { "PROPIA", "AJENA" }) })
            {
                var detail = (await Send(HttpMethod.Get, "api/Activos/1?idUsuarioSolicitante=4", 200, token)).GetProperty("data");
                check(detail.GetProperty("ordenes").EnumerateArray().Select(o => o.GetProperty("codigo").GetString()).Order().SequenceEqual(codes.Order()),
                    "Seguridad: el detalle expuso órdenes ajenas o perdió órdenes autorizadas");
                check(detail.GetProperty("cantidadOrdenes").GetInt32() == expected, "Seguridad: conteo del detalle expone órdenes ajenas");
                foreach (var path in new[] { "api/Activos", "api/Activos/SortDesc", "api/Activos/pagination/1/10?idCategoriaActivo=1&idEstadoActivo=1", "api/Activos/Vehículo/Name",
                    "api/Activos/by-categoria-activo/1", "api/Activos/by-estado-activo/1", "api/Activos/0/PriceHigher", "api/Activos/TopPrice" })
                {
                    var list = (await Send(HttpMethod.Get, path, 200, token)).GetProperty("data");
                    check(list.GetArrayLength() == 1 && list[0].GetProperty("cantidadOrdenes").GetInt32() == expected,
                        $"Seguridad: {path} no respeta el propietario en el conteo");
                }
                var categorias = (await Send(HttpMethod.Get, "api/Activos/categorias", 200, token)).GetProperty("data");
                check(categorias.GetArrayLength() == 1 && categorias[0].GetProperty("idCategoriaActivo").GetInt32() == 1,
                    "Seguridad: el rol no obtuvo las opciones de categoría del listado de vehículos.");
                await Send(HttpMethod.Get, "api/Activos/9999", 404, token);
            }
            check(FakeActivoRepository.Data[0].OrdenesMantenimiento.Count == 2, "Seguridad: una lectura modificó las órdenes originales");
        }
        finally
        {
            FakeActivoRepository.Data = previousData;
            FakeActivoRepository.Enabled = previousEnabled;
        }

        await CheckSqlAsync(check);
    }

    private static async Task CheckSqlAsync(Action<bool, string> check)
    {
        // Se captura el SQL real del repositorio sin abrir conexiones ni ejecutar comandos.
        var capture = new CaptureCommand();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .AddInterceptors(new SuppressConnection(), capture).Options;
        await using var context = new AppDbContext(options);
        var repository = new ActivoRepository(context);
        foreach (var owner in new int?[] { 3, null })
        {
            foreach (var detail in new[] { true, false })
            {
                capture.Sql = null;
                try
                {
                    if (detail) await repository.GetByIdAsync(1, owner);
                    else await repository.CountOrdenesByActivoAsync([1], idUsuarioSolicitante: owner);
                }
                catch (CapturedCommandException) { }
                check(capture.Sql is not null, "Seguridad: no se generó SQL para la consulta de activos");
                var ownerPredicate = Regex.IsMatch(capture.Sql!, @"\[IdUsuarioSolicitante\]\s*=\s*@");
                check(ownerPredicate == owner.HasValue, "Seguridad: el SQL no respeta el alcance del propietario");
                if (owner.HasValue) check(capture.Values.Contains(owner.Value), "Seguridad: falta el identificador del propietario en SQL");
                if (!detail) check(capture.Sql!.Contains("COUNT(*)"), "Seguridad: el conteo dejó de resolverse en SQL");
                check(context.ChangeTracker.Entries().Count() == 0, "Seguridad: la consulta rastrea entidades");
            }
        }
        capture.Sql = null;
        try { await repository.GetPaginationAsync(2, 10, idCategoriaActivo: 2, idEstadoActivo: 3); }
        catch (CapturedCommandException) { }
        var sqlActivos = capture.Sql ?? "";
        check(sqlActivos.Contains("COUNT(*)") && sqlActivos.Contains("[Eliminado]")
            && Regex.IsMatch(sqlActivos, @"\[IdCategoriaActivo\]\s*=\s*@")
            && Regex.IsMatch(sqlActivos, @"\[IdEstadoActivo\]\s*=\s*@")
            && capture.Values.Contains(2) && capture.Values.Contains(3),
            "Activos: el total paginado debe contar en SQL solo los vehículos que cumplen ambos filtros.");
        var repuestos = new RepuestoRepository(context);
        capture.Sql = null;
        try { await repuestos.GetPaginationAsync(2, 10, stockBajo: true); }
        catch (CapturedCommandException) { }
        var sqlRepuestos = capture.Sql ?? "";
        check(sqlRepuestos.Contains("COUNT(*)") && Regex.IsMatch(sqlRepuestos, @"\[StockActual\]\s*<\s*\[[^]]+\]\.\[StockMinimo\]"),
            "Repuestos: el total paginado debe contar en SQL únicamente las existencias menores al mínimo.");
        await CheckTecnicosElegiblesSqlAsync(context, capture, check);
        capture.Sql = null;
        try { await repository.GetParaEvaluacionPreventivaAsync(); }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null && capture.Sql.Contains("Operativo")
            && capture.Sql.Contains("En Mantenimiento") && capture.Sql.Contains("[Eliminado]"),
            "Preventivo: SQL no filtra los estados permitidos y la baja lógica.");
        check(!context.ChangeTracker.Entries().Any(), "Preventivo: la evaluación rastrea entidades.");
        var ordenes = new OrdenMantenimientoRepository(context);
        capture.Sql = null;
        try { await ordenes.GetUltimaLecturaKilometrajeAsync(41); }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null && capture.Sql.Contains("TOP(1)")
            && capture.Sql.Contains("[FechaLectura]") && capture.Sql.Contains("[IdLecturaUsoActivo] DESC")
            && capture.Values.Contains(41), "Preventivo: última lectura sin orden determinista o sin filtro de vehículo.");
        capture.Sql = null;
        try { await ordenes.GetActivoParaPreventivoAsync(41); }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null && capture.Values.Contains(41)
            && capture.Sql.Contains("[KilometrajeUltimoPreventivo]") && capture.Sql.Contains("[CategoriaActivo]"),
            "Preventivo: generación no consulta el vehículo con su base y categoría.");
        await CheckAsignacionTecnicoSqlAsync(context, capture, check);
        await CheckHorasTecnicoSqlAsync(context, capture, check);
        await CheckCostosTecnicosSqlAsync(context, capture, check);
        await CheckReporteHistorialSqlAsync(context, capture, check);
        await CheckDashboardSqlAsync(check);
    }

    public static async Task CheckDashboardSqlAsync(Action<bool, string> check)
    {
        var capture = new CaptureCommand();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .AddInterceptors(new SuppressConnection(), capture).Options;
        await using var context = new AppDbContext(options);
        var repository = new ReporteRepository(context);
        foreach (var filtrar in new[] { false, true })
        {
            capture.Sql = null;
            var desde = new DateTime(2026, 11, 24);
            var hasta = new DateTime(2026, 11, 25);
            try { await repository.GetOrdenesPorEstadoAsync(filtrar ? desde : null, filtrar ? hasta : null); }
            catch (CapturedCommandException) { }
            var sql = capture.Sql ?? "";
            check(sql.Contains("[EstadoOrden]") && sql.Contains("[OrdenMantenimiento]")
                && sql.Contains("LEFT JOIN") && sql.Contains("GROUP BY") && sql.Contains("COUNT(*)") && sql.Contains("SUM("),
                "Dashboard: debe agrupar, contar y sumar órdenes en SQL conservando los estados en cero.");
            check(Regex.IsMatch(sql, @"\[FechaSolicitud\]\s*>=\s*@") == filtrar
                && Regex.IsMatch(sql, @"\[FechaSolicitud\]\s*<\s*@") == filtrar,
                "Dashboard: límites de fecha de solicitud incorrectos en SQL.");
            if (filtrar) check(capture.Values.Contains(desde) && capture.Values.Contains(hasta), "Dashboard: parámetros de período incorrectos.");
            check(!sql.Contains("UPDATE ") && !sql.Contains("INSERT ") && !sql.Contains("DELETE ")
                && !context.ChangeTracker.Entries().Any(), "Dashboard: el reporte debe ser de solo lectura.");
        }
    }

    public static async Task CheckReporteHistorialSqlAsync(Action<bool, string> check)
    {
        var capture = new CaptureCommand();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .AddInterceptors(new SuppressConnection(), capture).Options;
        await using var context = new AppDbContext(options);
        await CheckReporteHistorialSqlAsync(context, capture, check);
    }

    private static async Task CheckReporteHistorialSqlAsync(AppDbContext context, CaptureCommand capture, Action<bool, string> check)
    {
        var repository = new ReporteRepository(context);
        var desde = new DateTime(2026, 11, 24);
        var hasta = new DateTime(2026, 11, 25);
        foreach (var owner in new int?[] { null, 3 })
        {
            capture.Sql = null;
            try { await repository.GetResumenHistorialAsync(41, desde, hasta, owner); }
            catch (CapturedCommandException) { }
            var sql = capture.Sql ?? "";
            check(sql.Contains("UNION ALL") && Regex.Matches(sql, "GROUP BY").Count == 2 && Regex.Matches(sql, @"COUNT\(").Count >= 4
                && sql.Contains("[OrdenesCompletadas]") && sql.Contains("Completada"),
                "Reporte B2: los totales generales y por tipo deben agregarse en la misma consulta SQL.");
            check(capture.Values.Contains(41) && capture.Values.Contains(desde) && capture.Values.Contains(hasta)
                && Regex.IsMatch(sql, @"\[FechaSolicitud\]\s*>=\s*@") && Regex.IsMatch(sql, @"\[FechaSolicitud\]\s*<\s*@"),
                "Reporte B2: estadísticas sin límites de fecha de solicitud o vehículo.");
            check(Regex.IsMatch(sql, @"\[IdUsuarioSolicitante\]\s*=\s*@") == owner.HasValue,
                "Reporte B2: estadísticas sin alcance de propietario.");
            foreach (var cambios in new[] { false, true })
            {
                capture.Sql = null;
                // Devuelve cero órdenes para alcanzar también la consulta real de cambios de estado.
                capture.EmptyReads = cambios ? 1 : 0;
                try { await repository.GetEventosAsync(41, desde, hasta, owner); }
                catch (CapturedCommandException) { }
                sql = capture.Sql ?? "";
                var fecha = cambios ? "FechaCambio" : "FechaSolicitud";
                check(sql.Contains(cambios ? "[HistorialEstadoActivo]" : "[OrdenMantenimiento]")
                    && Regex.IsMatch(sql, @"\[" + fecha + @"\]\s*>=\s*@")
                    && Regex.IsMatch(sql, @"\[" + fecha + @"\]\s*<\s*@")
                    && capture.Values.Contains(41) && capture.Values.Contains(desde) && capture.Values.Contains(hasta),
                    "Reporte B2: eventos sin filtros del período o del vehículo.");
                check(Regex.IsMatch(sql, @"\[IdUsuarioSolicitante\]\s*=\s*@") == owner.HasValue,
                    "Reporte B2: eventos exponen información de otro solicitante.");
                if (cambios) check(sql.Contains("[Usuario]") && sql.Contains("[Observacion]"), "Reporte B2: faltan usuario u observación.");
            }
        }
        capture.Sql = null;
        try { await repository.TieneAccesoAsync(41, 3); }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null && capture.Sql.Contains("EXISTS") && capture.Values.Contains(41)
            && capture.Values.Contains(3), "Reporte B2: permiso sin comprobar vehículo y solicitante.");
        check(!context.ChangeTracker.Entries().Any(), "Reporte B2: las consultas rastrean entidades.");
    }

    private static async Task CheckCostosTecnicosSqlAsync(AppDbContext context, CaptureCommand capture, Action<bool, string> check)
    {
        capture.Sql = null;
        try { await new OrdenMantenimientoRepository(context).GetTecnicosAsignadosAsync(41); }
        catch (CapturedCommandException) { }
        var sql = capture.Sql ?? "";
        check(sql.Contains("[OrdenTecnico]") && Regex.IsMatch(sql, @"\[IdOrdenMantenimiento\]\s*=\s*@")
            && capture.Values.Contains(41), "Costos: SQL no filtra por la orden solicitada.");
        check(sql.Contains("[HorasTrabajadas]") && sql.Contains("[TarifaHoraAplicada]") && sql.Contains("[FechaAsignacion]")
            && sql.Contains("[NombreCompleto]") && sql.Contains("[Especialidad]") && sql.Contains("[IdEspecialidadRequerida]"),
            "Costos: SQL no carga los datos de la asignación y su especialidad requerida.");
        check(!sql.Contains("[TecnicoEspecialidad]") && !Regex.IsMatch(sql, @"\[(Activo|Disponible)\]\s*="),
            "Costos: SQL duplica técnicos por especialidad o excluye asignados inactivos/no disponibles.");
        check(!sql.Contains("UPDATE ") && !sql.Contains("INSERT ") && !sql.Contains("DELETE ")
            && context.ChangeTracker.Entries().Count() == 0, "Costos: la consulta intenta persistir datos.");
    }

    private static async Task CheckHorasTecnicoSqlAsync(AppDbContext context, CaptureCommand capture, Action<bool, string> check)
    {
        var repository = new OrdenMantenimientoRepository(context);
        capture.Sql = null;
        try { await repository.RegistrarHorasAsync(41, 7, 2.25m); }
        catch (CapturedCommandException) { }
        var sql = capture.Sql ?? "";
        check(sql.Contains("UPDATE ") && sql.Contains("[OrdenTecnico]")
            && Regex.IsMatch(sql, @"SET\s+\[\w+\]\.\[HorasTrabajadas\]\s*=\s*\[\w+\]\.\[HorasTrabajadas\]\s*\+\s*@"),
            "Horas: SQL debe incrementar el acumulado de forma atómica.");
        check(Regex.IsMatch(sql, @"\[IdOrdenMantenimiento\]\s*=\s*@")
            && Regex.IsMatch(sql, @"\[IdTecnico\]\s*=\s*@")
            && capture.Values.Contains(41) && capture.Values.Contains(7) && capture.Values.Contains(2.25m),
            "Horas: SQL no filtra la asignación o no usa el incremento solicitado.");
        check(sql.Contains("[EstadoOrden]") && sql.Contains("En Ejecución"), "Horas: SQL no protege el estado al escribir.");
        check(!sql.Contains("[TarifaHoraAplicada]") && !sql.Contains("[FechaAsignacion]") && !sql.Contains("[CostoTotal]")
            && !sql.Contains("INSERT ") && !sql.Contains("DELETE "),
            "Horas: SQL modifica campos ajenos a las horas.");
        check(context.ChangeTracker.Entries().Count() == 0, "Horas: la actualización rastrea otras entidades.");
        capture.NonQueryResult = 0;
        try
        {
            check(await repository.RegistrarHorasAsync(41, 7, 2.25m) is null,
                "Horas: una actualización sin filas debe informar el conflicto.");
        }
        finally { capture.NonQueryResult = null; }
    }

    private static async Task CheckAsignacionTecnicoSqlAsync(AppDbContext context, CaptureCommand capture, Action<bool, string> check)
    {
        var repository = new OrdenMantenimientoRepository(context);
        capture.Sql = null;
        try { await repository.TieneTecnicoAsignadoAsync(41, 7); }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null && capture.Sql.Contains("EXISTS")
            && Regex.IsMatch(capture.Sql, @"\[IdOrdenMantenimiento\]\s*=\s*@")
            && Regex.IsMatch(capture.Sql, @"\[IdTecnico\]\s*=\s*@")
            && capture.Values.Contains(41) && capture.Values.Contains(7),
            "Asignación: SQL no verifica el par orden/técnico.");
        var key = context.Model.FindEntityType(typeof(OrdenTecnico))!.FindPrimaryKey()!;
        check(key.Properties.Select(p => p.Name).SequenceEqual(new[] { "IdOrdenMantenimiento", "IdTecnico" }),
            "Asignación: falta la clave compuesta que impide duplicados concurrentes.");

        capture.Sql = null;
        var fecha = DateTime.UtcNow;
        context.Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        try
        {
            await repository.AsignarTecnicoAsync(new OrdenTecnico { IdOrdenMantenimiento = 41, IdTecnico = 7,
                FechaAsignacion = fecha, HorasTrabajadas = 0m, TarifaHoraAplicada = 4500.50m });
        }
        catch (CapturedCommandException) { }
        catch (DbUpdateException ex) when (ex.InnerException is CapturedCommandException) { }
        check(capture.Sql is not null && capture.Sql.Contains("INSERT INTO [OrdenTecnico]")
            && !capture.Sql.Contains("UPDATE ") && !capture.Sql.Contains("DELETE "),
            "Asignación: el repositorio debe insertar únicamente OrdenTecnico.");
        check(capture.Values.Contains(41) && capture.Values.Contains(7) && capture.Values.Contains(fecha)
            && capture.Values.Contains(0m) && capture.Values.Contains(4500.50m),
            "Asignación: SQL no conserva fecha, horas y tarifa recibidas del servicio.");
        check(context.ChangeTracker.Entries().All(e => e.Entity is OrdenTecnico && e.State == EntityState.Added),
            "Asignación: se intentó guardar otra entidad.");
        context.ChangeTracker.Clear();
    }

    private static async Task CheckTecnicosElegiblesSqlAsync(AppDbContext context, CaptureCommand capture, Action<bool, string> check)
    {
        capture.Sql = null;
        try
        {
            await new OrdenMantenimientoRepository(context).GetTecnicosElegiblesAsync(41, 6);
        }
        catch (CapturedCommandException) { }
        check(capture.Sql is not null, "Elegibles: no se generó SQL.");
        var sql = capture.Sql!;
        check(Regex.IsMatch(sql, @"\[Activo\]\s*=\s*CAST\(1 AS bit\)")
            && Regex.IsMatch(sql, @"\[Disponible\]\s*=\s*CAST\(1 AS bit\)"), "Elegibles: SQL no filtra activos y disponibles.");
        check(Regex.IsMatch(sql, @"\[IdEspecialidad\]\s*=\s*@") && capture.Values.Contains(6),
            "Elegibles: SQL no filtra la especialidad requerida.");
        check(sql.Contains("NOT EXISTS") && sql.Contains("[OrdenTecnico]")
            && Regex.IsMatch(sql, @"\[IdOrdenMantenimiento\]\s*=\s*@") && capture.Values.Contains(41)
            && Regex.IsMatch(sql, @"\[\w+\]\.\[IdTecnico\]\s*=\s*\[\w+\]\.\[IdTecnico\]"),
            "Elegibles: SQL no excluye las asignaciones del técnico a esta orden.");
        check(sql.Contains("[NivelCertificacion]") && sql.Contains("[TarifaHora]") && sql.Contains("[Especialidad]"),
            "Elegibles: SQL no carga los datos requeridos por Mapster.");
        check(context.ChangeTracker.Entries().Count() == 0, "Elegibles: la consulta rastrea entidades.");
    }

    private sealed class CapturedCommandException : Exception { }

    private sealed class SuppressConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection, ConnectionEventData eventData,
            InterceptionResult result, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class CaptureCommand : DbCommandInterceptor
    {
        public string? Sql;
        public object?[] Values = [];
        public int? NonQueryResult;
        public int EmptyReads;
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Sql = command.CommandText;
            Values = command.Parameters.Cast<DbParameter>().Select(p => p.Value).ToArray();
            if (NonQueryResult.HasValue)
                return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(NonQueryResult.Value));
            throw new CapturedCommandException();
        }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,
            InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Sql = command.CommandText;
            Values = command.Parameters.Cast<DbParameter>().Select(p => p.Value).ToArray();
            if (EmptyReads > 0)
            {
                EmptyReads--;
                return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(new System.Data.DataTable().CreateDataReader()));
            }
            throw new CapturedCommandException();
        }
    }
}
