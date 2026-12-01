using P.Infraestructure.Interfaces;
using P.Infraestructure.Data.Seed;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text;
using Mapster;
using MapsterMapper;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.Exceptions;
using P.Domain.MaintenanceOrders;
using ProyectoMaquinaIndustrial.Configuration;
using ProyectoMaquinaIndustrial.Controllers;
using ProyectoMaquinaIndustrial.Handlers;
using P.Infraestructure.Implementation;
using P.Domain.DTO.PatternResult;
using ProyectoMaquinaIndustrial;

// Este host no ejecuta Program.cs de la API ni registra AppDbContext.
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Cors:AllowedOrigins:0"] = "http://localhost:5173"
});
const string testJwtKey = "clave-de-pruebas-jwt-con-mas-de-treinta-y-dos-caracteres-seguros";
const string testJwtIssuer = "ProyectoWeb2Vehicular.API";
const string testJwtAudience = "ProyectoWeb2Vehicular.Frontend";
var logs = new CapturedLogs();
builder.Logging.ClearProviders();
builder.Logging.AddProvider(logs);
builder.Services.AddApiControllers().AddApplicationPart(typeof(ActivoController).Assembly);
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
MapsterConfig.Configure();
builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
builder.Services.AddScoped<IMapper, ServiceMapper>();
foreach (var contract in typeof(IActivoRepository).Assembly.GetTypes()
    .Where(type => type.IsInterface && !type.ContainsGenericParameters && type.Name.EndsWith("Repository")))
    builder.Services.AddSingleton(contract, DispatchProxy.Create(contract, typeof(FakeRepository)));
var usuarios = new FakeUsuarioRepository();
builder.Services.AddSingleton<IUsuarioRepository>(usuarios);
var categories = new FakeCategoriaRepository();
builder.Services.AddSingleton<ICategoriaActivoRepository>(categories);
var personal = new FakePersonalData();
builder.Services.AddSingleton<ITecnicoRepository>(new FakeTecnicoRepository(personal));
builder.Services.AddSingleton<IEspecialidadRepository>(new FakeEspecialidadRepository(personal));
var inventario = new FakeInventarioData();
builder.Services.AddSingleton<IRepuestoRepository>(new FakeRepuestoRepository(inventario));
builder.Services.AddSingleton<IProveedorRepository>(new FakeProveedorRepository(inventario));
builder.Services.AddSingleton<IActivoRepository>(DispatchProxy.Create<IActivoRepository, FakeActivoRepository>());
builder.Services.AddSingleton<IOrdenMantenimientoRepository>(DispatchProxy.Create<IOrdenMantenimientoRepository, FakePreventivaRepository>());
builder.Services.AddSingleton<IReporteRepository>(new FakeReporteRepository());
var imageDirectory = Path.Combine(Path.GetTempPath(), "ActivoChecks-" + Guid.NewGuid());
builder.Services.AddSingleton<IFileStorageService>(new LocalFileStorageService(imageDirectory));
var testTokenService = new JwtTokenService(testJwtKey, testJwtIssuer, testJwtAudience, 60);
builder.Services.AddSingleton<IJwtTokenService>(testTokenService);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = testJwtIssuer,
            ValidateAudience = true,
            ValidAudience = testJwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(testJwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ApiConfiguration.ValidateJwtUser,
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = "Bearer";
                var result = Result<object>.Failure(
                    401, "Unauthorized",
                    "Debe iniciar sesión: el token no se envió, es inválido o está vencido.",
                    "AUTENTICACION_REQUERIDA");
                result.TraceId = context.HttpContext.TraceIdentifier;
                await context.Response.WriteAsJsonAsync(result);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                var result = Result<object>.Failure(
                    403, "Forbidden",
                    "Su rol no tiene permiso para realizar esta operación.",
                    "ACCESO_DENEGADO");
                result.TraceId = context.HttpContext.TraceIdentifier;
                await context.Response.WriteAsJsonAsync(result);
            }
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.AdminOnly,
        policy => policy.RequireRole("Administrador"));
    options.AddPolicy(AuthorizationPolicies.FleetManagers,
        policy => policy.RequireRole("Administrador", "Coordinador/Técnico"));
    options.AddPolicy(AuthorizationPolicies.OrderRequesters,
        policy => policy.RequireRole("Administrador", "Solicitante/Consulta"));
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
foreach (var contract in typeof(IActivoService).Assembly.GetTypes()
    .Where(type => type.IsInterface && !type.ContainsGenericParameters && type.Name.EndsWith("Service")
        && type != typeof(IFileStorageService) && type != typeof(IJwtTokenService)))
{
    var implementation = typeof(ActivoService).Assembly.GetType("P.Application.Implementation." + contract.Name[1..])!;
    builder.Services.AddScoped(contract, implementation);
}
await using var app = builder.Build();
app.UseApiSecurityHeaders();
app.UseExceptionHandler();
app.UseApiErrorHandling();
using var imageProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(imageDirectory);
app.UseStaticFiles(new StaticFileOptions { FileProvider = imageProvider, RequestPath = ActivoService.ActivoImagesUrl.TrimEnd('/') });
app.UseCors(ApiConfiguration.FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi().AllowAnonymous();
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient { BaseAddress = new Uri(address) };
    using var anonymousClient = new HttpClient { BaseAddress = new Uri(address) };
    var (adminToken, _) = testTokenService.CreateToken(1, "admin", "Administrador", "Administrador");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
    var roleTokens = new Dictionary<string, string>
    {
        ["Administrador"] = adminToken,
        ["Coordinador/Técnico"] = testTokenService.CreateToken(2, "abogantes", "Andrea Bogantes", "Coordinador/Técnico").Token,
        ["Solicitante/Consulta"] = testTokenService.CreateToken(3, "cmendez", "Carlos Méndez", "Solicitante/Consulta").Token,
        ["SolicitanteInactivo"] = testTokenService.CreateToken(99, "inactivo", "Usuario Inactivo", "Solicitante/Consulta").Token
    };
    int checks = 0;
    void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
    if (args.Contains("--entrada-stock"))
    {
        await RepuestoChecks.RunAsync(client, app.Services, inventario, Check);
        await RepuestosChecks.RunAsync(client, app.Services, inventario, Check);
        await EntradaStockChecks.RunAsync(anonymousClient, app.Services, inventario, testTokenService, Check);
        Console.WriteLine($"OK: {checks} comprobaciones de entradas de stock. SQL interceptado, sin base de datos.");
        return;
    }
    if (args.Contains("--detalle"))
    {
        await DetalleOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
        Console.WriteLine($"OK: {checks} comprobaciones del detalle de órdenes. Sin base de datos.");
        return;
    }
    if (args.Contains("--preventivo"))
    {
        await PreventivoChecks.RunAsync(anonymousClient, testTokenService, Check);
        await CicloPreventivoChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
        Console.WriteLine($"OK: {checks} comprobaciones preventivas. Sin base de datos.");
        return;
    }
    if (args.Contains("--reporte-historial"))
    {
        await ReporteHistorialChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
        await SeguridadChecks.CheckReporteHistorialSqlAsync(Check);
        Console.WriteLine($"OK: {checks} comprobaciones del reporte B2. Sin base de datos.");
        return;
    }
    if (args.Contains("--dashboard"))
    {
        await DashboardChecks.RunAsync(anonymousClient, app.Services, inventario, testTokenService, Check);
        await SeguridadChecks.CheckDashboardSqlAsync(Check);
        Console.WriteLine($"OK: {checks} comprobaciones del dashboard A1. Sin base de datos.");
        return;
    }
    if (args.Contains("--usuarios"))
    {
        await UsuariosChecks.RunAsync(anonymousClient, app.Services, usuarios, testTokenService, Check);
        Console.WriteLine($"OK: {checks} comprobaciones de usuarios, autorización y login. Sin base de datos.");
        return;
    }
    async Task<JsonElement> Get(string path, int status)
    {
        using var response = await client.GetAsync(path);
        var json = await response.Content.ReadAsStringAsync();
        Check((int)response.StatusCode == status, $"{path}: esperaba {status}, recibió {response.StatusCode}: {json}");
        var body = JsonDocument.Parse(json).RootElement.Clone();
        Check(body.GetProperty("status").GetInt32() == status, "Status del cuerpo inconsistente");
        Check(body.GetProperty("isSuccess").GetBoolean() == (status < 400), "IsSuccess inconsistente");
        Check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Falta traceId");
        Check(body.GetProperty("timestamp").GetDateTime().Kind == DateTimeKind.Utc, "Timestamp no UTC");
        Check(body.TryGetProperty("codigo", out _) && body.TryGetProperty("mensaje", out _), "Faltan campos del contrato");
        Check(response.Headers.TryGetValues("X-Content-Type-Options", out var contentTypeOptions)
            && contentTypeOptions.Single() == "nosniff", "Falta X-Content-Type-Options");
        Check(response.Headers.TryGetValues("X-Frame-Options", out var frameOptions)
            && frameOptions.Single() == "DENY", "Falta X-Frame-Options");
        Check(response.Headers.TryGetValues("Content-Security-Policy", out var csp)
            && csp.Single() == "default-src 'none'; frame-ancestors 'none'", "Falta Content-Security-Policy");
        Check(!response.Headers.Contains("Server"), "Kestrel expuso el header Server");
        return body;
    }
    async Task<(int Status, JsonElement Body)> SendAsRole(
        string role, HttpMethod method, string path, object? payload = null)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", roleTokens[role]);
        if (payload is not null)
            request.Content = JsonContent.Create(payload);
        using var response = await anonymousClient.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonDocument.Parse(content).RootElement.Clone();
        return ((int)response.StatusCode, body);
    }

    using (var allowedCors = new HttpRequestMessage(HttpMethod.Get, "api/Activos"))
    {
        allowedCors.Headers.Add("Origin", "http://localhost:5173");
        using var response = await client.SendAsync(allowedCors);
        Check(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins)
            && origins.Single() == "http://localhost:5173", "CORS no autorizó el FrontEnd configurado");
    }
    using (var blockedCors = new HttpRequestMessage(HttpMethod.Get, "api/Activos"))
    {
        blockedCors.Headers.Add("Origin", "https://example.com");
        using var response = await client.SendAsync(blockedCors);
        Check(!response.Headers.Contains("Access-Control-Allow-Origin"), "CORS autorizó un origen desconocido");
    }
    using (var blockedMethod = new HttpRequestMessage(HttpMethod.Options, "api/Activos"))
    {
        blockedMethod.Headers.Add("Origin", "http://localhost:5173");
        blockedMethod.Headers.Add("Access-Control-Request-Method", "PATCH");
        using var response = await client.SendAsync(blockedMethod);
        Check(!response.Headers.TryGetValues("Access-Control-Allow-Methods", out var methods)
            || !methods.Any(value => value.Split(',').Any(method => method.Trim() == "PATCH")),
            "CORS autorizó el verbo PATCH");
    }
    using (var authPreflight = new HttpRequestMessage(HttpMethod.Options, "api/Auth/login"))
    {
        authPreflight.Headers.Add("Origin", "http://localhost:5173");
        authPreflight.Headers.Add("Access-Control-Request-Method", "POST");
        authPreflight.Headers.Add("Access-Control-Request-Headers", "Authorization, Content-Type");
        using var response = await client.SendAsync(authPreflight);
        Check(response.Headers.TryGetValues("Access-Control-Allow-Headers", out var headers)
            && headers.SelectMany(value => value.Split(','))
                .Select(value => value.Trim())
                .Contains("Authorization", StringComparer.OrdinalIgnoreCase),
            "CORS no autorizó el header Authorization");
    }

    var actions = app.Services.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
        .OfType<ControllerActionDescriptor>().Where(a => a.ControllerTypeInfo.Assembly == typeof(ActivoController).Assembly).ToArray();
    var getActions = actions.Where(a => a.MethodInfo.IsDefined(typeof(HttpGetAttribute))).ToArray();
    Check(getActions.Length == 95, $"Cambió el número de consultas: {getActions.Length}");
    Check(actions.Length - getActions.Length == 44, "Cambió el número de operaciones de escritura");

    var policyProvider = app.Services.GetRequiredService<IAuthorizationPolicyProvider>();
    foreach (var policy in actions.SelectMany(action => action.EndpointMetadata.OfType<IAuthorizeData>())
        .Select(attribute => attribute.Policy).Where(policy => !string.IsNullOrEmpty(policy)).Distinct())
        Check(await policyProvider.GetPolicyAsync(policy!) is not null, $"Falta registrar la política {policy}");

    // Coordinador/Técnico puede gestionar la ejecución de las órdenes y sus técnicos.
    var businessWriteActions = actions
        .Where(action => !action.MethodInfo.IsDefined(typeof(HttpGetAttribute)) && action.ControllerName != "Auth"
            && !(action.ControllerName == "OrdenMantenimiento"
                && action.MethodInfo.Name is "AsignarTecnicoAsync" or "RegistrarHorasAsync" or "DiagnosticarAsync"
                    or "IniciarEjecucionAsync" or "CancelarAsync" or "CompletarAsync" or "AgregarRepuestoAsync"
                    or "ReanudarAsync"))
        .ToArray();
    foreach (var action in businessWriteActions)
    {
        var path = Regex.Replace(action.AttributeRouteInfo!.Template!, @"\{([^}:]+)(?::[^}]+)?\}", match =>
            match.Groups[1].Value switch { "pageNumber" => "1", "pageSize" => "10", var id when id.StartsWith("id") => "999", _ => "prueba" });
        var httpMethod = action.MethodInfo
            .GetCustomAttributes()
            .OfType<Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute>()
            .SelectMany(attribute => attribute.HttpMethods)
            .Select(method => new HttpMethod(method))
            .Single();
        var denied = await SendAsRole("Coordinador/Técnico", httpMethod, path);
        Check(denied.Status == 403, $"Coordinador/Técnico pudo ejecutar {httpMethod} {path}: {denied.Status}");
        Check(denied.Body.GetProperty("codigo").GetString() == "ACCESO_DENEGADO", "El 403 no usa el código esperado");
        Check(!string.IsNullOrWhiteSpace(denied.Body.GetProperty("traceId").GetString()), "El 403 no incluye traceId");
        Check(!denied.Body.GetProperty("detail").GetString()!.Contains("Administrador", StringComparison.OrdinalIgnoreCase),
            "El 403 reveló el rol requerido");
    }

    var technicianRead = await SendAsRole("Coordinador/Técnico", HttpMethod.Get, "api/Activos");
    Check(technicianRead.Status == 200, "Coordinador/Técnico no pudo consultar activos");
    var technicianSuppliers = await SendAsRole("Solicitante/Consulta", HttpMethod.Get, "api/Proveedores");
    Check(technicianSuppliers.Status == 403, "Solicitante/Consulta pudo consultar proveedores");
    var supervisorSuppliers = await SendAsRole("Coordinador/Técnico", HttpMethod.Get, "api/Proveedores");
    Check(supervisorSuppliers.Status == 200, "Coordinador/Técnico no pudo consultar proveedores");

    var supervisorAssetWrite = await SendAsRole("Coordinador/Técnico", HttpMethod.Post, "api/Activos", new { });
    Check(supervisorAssetWrite.Status == 403, "Coordinador/Técnico pudo registrar activos");
    var supervisorOrderWrite = await SendAsRole("Solicitante/Consulta", HttpMethod.Post, "api/OrdenesMantenimiento", new
    {
        IdActivo = 1,
        IdTipoMantenimiento = 1,
        Motivo = "Solicitud creada por el solicitante autenticado",
        Prioridad = "Alta",
        IdUsuarioSolicitante = 999
    });
    Check(supervisorOrderWrite.Status == 201, "Solicitante/Consulta no pudo crear una orden válida");
    Check(supervisorOrderWrite.Body.GetProperty("data").GetProperty("idUsuarioSolicitante").GetInt32() == 3,
        "La orden no tomó el usuario Solicitante/Consulta desde el claim sub");
    var createdOrderData = supervisorOrderWrite.Body.GetProperty("data");
    Check(createdOrderData.GetProperty("accionesDisponibles").GetArrayLength() == 0,
        "La solicitud devolvió acciones de proceso al rol Solicitante/Consulta");
    var createdOrderId = createdOrderData.GetProperty("idOrdenMantenimiento").GetInt32();
    var adminOrderDetail = await SendAsRole("Administrador", HttpMethod.Get, $"api/OrdenesMantenimiento/{createdOrderId}");
    Check(adminOrderDetail.Status == 200
        && adminOrderDetail.Body.GetProperty("data").GetProperty("accionesDisponibles")
            .EnumerateArray().Select(item => item.GetString()).SequenceEqual(["Cancelar"]),
        "El detalle no calculó las acciones de la orden para el Administrador");
    var coordinatorOrderDetail = await SendAsRole("Coordinador/Técnico", HttpMethod.Get, $"api/OrdenesMantenimiento/{createdOrderId}");
    Check(coordinatorOrderDetail.Status == 200
        && coordinatorOrderDetail.Body.GetProperty("data").GetProperty("accionesDisponibles")
            .EnumerateArray().Select(item => item.GetString()).SequenceEqual(["Diagnosticar", "Cancelar"]),
        "El detalle no calculó las acciones de la orden para el Coordinador/Técnico");
    var inactiveOrderWrite = await SendAsRole("SolicitanteInactivo", HttpMethod.Post, "api/OrdenesMantenimiento", new
    {
        IdActivo = 1,
        IdTipoMantenimiento = 1,
        Motivo = "Solicitud de un usuario que fue desactivado",
        Prioridad = "Alta"
    });
    Check(inactiveOrderWrite.Status == 400
        && inactiveOrderWrite.Body.GetProperty("codigo").GetString() == "USUARIO_INACTIVO",
        "Una orden aceptó un usuario autenticado que ya no está activo");
    var supervisorCategoryWrite = await SendAsRole("Coordinador/Técnico", HttpMethod.Post, "api/CategoriasActivo", new { });
    Check(supervisorCategoryWrite.Status == 403, "Coordinador/Técnico pudo registrar categorías reservadas al Administrador");
    var supervisorSupplierWrite = await SendAsRole("Coordinador/Técnico", HttpMethod.Post, "api/Proveedores", new { });
    Check(supervisorSupplierWrite.Status == 403, "Coordinador/Técnico pudo registrar proveedores reservados al Administrador");
    var requesterOrders = await SendAsRole("Solicitante/Consulta", HttpMethod.Get, "api/OrdenesMantenimiento/mis-solicitudes");
    Check(requesterOrders.Status == 200, "Solicitante/Consulta no pudo consultar sus solicitudes");
    var coordinatorOrders = await SendAsRole("Coordinador/Técnico", HttpMethod.Get, "api/OrdenesMantenimiento/mis-solicitudes");
    Check(coordinatorOrders.Status == 403, "Coordinador/Técnico pudo consultar el endpoint exclusivo del solicitante");
    var adminCategoryWrite = await SendAsRole("Administrador", HttpMethod.Post, "api/CategoriasActivo", new { });
    Check(adminCategoryWrite.Status == 400, "Administrador no superó la autorización para registrar categorías");
    var adminSupplierWrite = await SendAsRole("Administrador", HttpMethod.Post, "api/Proveedores", new { });
    Check(adminSupplierWrite.Status == 400, "Administrador no superó la autorización para registrar proveedores");

    foreach (var action in getActions)
    {
        var path = Regex.Replace(action.AttributeRouteInfo!.Template!, @"\{([^}:]+)(?::[^}]+)?\}", match =>
            match.Groups[1].Value switch { "pageNumber" => "1", "pageSize" => "10", "price" => "0", var id when id.StartsWith("id") => "999", _ => "prueba" });
        var status = action.MethodInfo.Name == "GetMisSolicitudesAsync" ? 403
            : action.MethodInfo.Name is "GetByIdAsync" or "GetHistorialAsync" or "CompararProveedoresAsync" or "GetTecnicosElegiblesAsync"
                or "GetTecnicosAsignadosAsync" or "GetRepuestosAsync" or "GetLecturasAsync" or "GetHistorialActivoAsync" ? 404 : 200;
        var body = await Get(path, status);
        if (status == 404)
            Check(body.GetProperty("codigo").GetString() == "NO_ENCONTRADO", "Código de recurso ausente");
        if (action.MethodInfo.Name == "GetPaginationAsync")
        {
            var expectedCount = action.ControllerName is "CategoriaActivo" or "Tecnico" or "Especialidad" or "Repuesto" or "Proveedor" ? 0 : 12;
            Check(body.GetProperty("totalRecords").GetInt32() == expectedCount, "TotalRecords incorrecto");
            Check(body.GetProperty("totalPages").GetInt32() == (int)Math.Ceiling(expectedCount / 10d), "TotalPages incorrecto");
        }
    }
    var detail = await Get("api/Activos/1", 200);
    Check(detail.GetProperty("data").GetProperty("idActivo").GetInt32() == 1, "El DTO no se mapeó");
    var empty = await Get("api/Activos", 200);
    Check(empty.GetProperty("data").GetArrayLength() == 0, "El listado vacío debe ser []");
    var count = await Get("api/Activos/Count", 200);
    Check(count.GetProperty("data").GetInt32() == 12, "Se perdió el contador");
    var exists = await Get("api/Activos/prueba/exists", 200);
    Check(!exists.GetProperty("data").GetBoolean(), "Se perdió el booleano false");

    foreach (var path in new[] { "api/Activos/0", "api/Activos/-1", "api/Activos/by-categoria-activo/0",
        "api/Activos/pagination/0/10", "api/Activos/pagination/1/0", "api/Activos/pagination/1/101",
        "api/Activos/pagination/2147483647/100", "api/Activos/%20/Name",
        "api/Activos/%27%20OR%201%3D1%20--/Name", "api/Activos/-1/PriceHigher" })
    {
        var calls = FakeRepository.Calls;
        var error = await Get(path, 400);
        Check(error.GetProperty("errores").EnumerateObject().Any(), "Faltan errores por campo");
        Check(FakeRepository.Calls == calls, "La validación consultó el repositorio");
        var trace = error.GetProperty("traceId").GetString()!;
        Check(logs.Entries.Any(log => log.Level == LogLevel.Warning && log.Message.Contains(trace)), "Validación sin Warning correlacionado");
    }
    foreach (var (id, status) in new[] { (2, 400), (3, 409), (4, 404), (5, 500) })
    {
        var body = await Get($"api/Activos/{id}", status);
        var trace = body.GetProperty("traceId").GetString()!;
        Check(logs.Entries.Any(log => log.Level == (status == 500 ? LogLevel.Error : LogLevel.Warning)
            && log.Exception is not null && log.Message.Contains(trace)), "Excepción sin log correlacionado");
        if (status == 500) Check(!body.ToString().Contains("detalle-interno"), "Se filtró información interna");
    }
    await Get("api/ruta-inexistente", 404);
    using (var response = await client.PatchAsync("api/Activos", null))
    {
        Check((int)response.StatusCode == 405, "Verbo inválido no devuelve 405");
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Check(body.GetProperty("status").GetInt32() == 405 && body.TryGetProperty("traceId", out _), "405 sin contrato uniforme");
    }
    // Escrituras de Activo (alta, edicion, baja logica): validacion 400 y 404 sin tocar la base.
    using (var response = await client.PostAsJsonAsync("api/Activos", new { codigo = "X" }))
        Check((int)response.StatusCode == 400, $"POST api/Activos inválido: {response.StatusCode}: {await response.Content.ReadAsStringAsync()}. {logs.Entries.LastOrDefault(log => log.Level == LogLevel.Error).Exception}");
    using (var response = await client.PostAsJsonAsync("api/Activos", new
    {
        codigo = "ACT-001", nombre = "<script>alert(1)</script>", descripcion = "Descripción segura",
        idCategoriaActivo = 1, fechaAdquisicion = "2024-01-15", costoReferencia = 10,
        marca = "Toyota", modelo = "Hilux", placa = "TST-100", vin = "8AJHA3CD4R1234100",
        anio = 2024, tipoCombustible = "Diésel", ubicacion = "Plantel", criticidad = "Media",
        kilometrajeUltimoPreventivo = 0, intervaloMantenimientoKilometros = 8000
    }))
        Check((int)response.StatusCode == 400, "La validación permitió guardar texto con <script>");
    var activoValido = new { codigo = "ACT-001", nombre = "Activo", descripcion = "Descripcion", idCategoriaActivo = 1,
        fechaAdquisicion = "2024-01-15", costoReferencia = 10, marca = "Toyota", modelo = "Hilux",
        placa = "TST-100", vin = "8AJHA3CD4R1234100", anio = 2024, tipoCombustible = "Diésel",
        ubicacion = "Plantel", criticidad = "Media", kilometrajeUltimoPreventivo = 0, intervaloMantenimientoKilometros = 8000 };
    using (var response = await client.PutAsJsonAsync("api/Activos/999", activoValido))
        Check((int)response.StatusCode == 404, "PUT api/Activos de un activo ausente debe responder 404");
    using (var response = await client.DeleteAsync("api/Activos/999"))
        Check((int)response.StatusCode == 404, "DELETE api/Activos de un activo ausente debe responder 404");
    using (var scope = app.Services.CreateScope())
    {
        var service = scope.ServiceProvider.GetRequiredService<IActivoService>();
        var calls = FakeRepository.Calls;
        var invalid = await service.GetPaginationAsync(int.MaxValue, 100);
        Check(!invalid.IsSuccess && invalid.Status == 400 && FakeRepository.Calls == calls, "Paginación inválida directa al servicio");
    }
    async Task<JsonElement> Write(HttpMethod method, string path, object? payload, int status)
    {
        using var request = new HttpRequestMessage(method, path);
        if (payload is not null) request.Content = JsonContent.Create(payload);
        using var response = await client.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        Check((int)response.StatusCode == status, $"{method} {path}: {response.StatusCode}: {json}");
        var body = JsonDocument.Parse(json).RootElement.Clone();
        Check(body.GetProperty("status").GetInt32() == status, "Status de escritura inconsistente");
        Check(body.GetProperty("isSuccess").GetBoolean() == (status < 400), "IsSuccess de escritura inconsistente");
        Check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "Escritura sin traceId");
        if (status == 201)
        {
            Check(response.Headers.Location is not null, "Creación sin Location");
            using var readBack = await client.GetAsync(response.Headers.Location);
            Check(readBack.IsSuccessStatusCode, "Location no permite consultar el recurso creado");
        }
        return body;
    }

    foreach (var description in new string?[] { null, "", "   " })
    {
        var before = categories.Writes;
        var error = await Write(HttpMethod.Post, "api/CategoriasActivo", new {
            Nombre = "Prueba", Descripcion = description, IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 400);
        Check(error.GetProperty("errores").TryGetProperty("Descripcion", out _), "Falta error de descripción");
        Check(categories.Writes == before, "La validación de descripción permitió guardar");
        await Write(HttpMethod.Put, "api/CategoriasActivo/1", new {
            Nombre = "Prueba", Descripcion = description, IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 400);
        Check(categories.Writes == before, "La actualización inválida permitió guardar");
    }
    await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        Nombre = "<script>alert(1)</script>", Descripcion = "Descripción segura",
        IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 400);
    await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        Nombre = " A ", Descripcion = "Nombre demasiado corto", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 400);
    await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        Nombre = "Sin descripción", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 400);
    var variableInvalida = new { Nombre = "Prueba", Descripcion = "Regla inválida", VariableControl = "Horas",
        IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 };
    foreach (var (metodo, ruta) in new[] { (HttpMethod.Post, "api/CategoriasActivo"), (HttpMethod.Put, "api/CategoriasActivo/1") })
    {
        var invalida = await Write(metodo, ruta, variableInvalida, 400);
        Check(invalida.GetProperty("errores").TryGetProperty("VariableControl", out _), "Falta validar la variable de control.");
    }
    var created = await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        VariableControl = "Kilometraje", Nombre = "  Pickups  ", Descripcion = "Tipos de vehículo", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 201);
    Check(created.GetProperty("data").GetProperty("nombre").GetString() == "Pickups", "Nombre no normalizado");
    var categoryId = created.GetProperty("data").GetProperty("idCategoriaActivo").GetInt32();
    await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        Nombre = "Pickups", Descripcion = "Duplicada", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 409);
    categories.AddActivo(categoryId);
    var categoryDetail = await Get($"api/CategoriasActivo/{categoryId}", 200);
    Check(categoryDetail.GetProperty("data").GetProperty("activos")[0].GetProperty("estado").GetString() == "Operativo", "Falta estado del activo");
    var categoryList = await Get("api/CategoriasActivo", 200);
    Check(categoryList.GetProperty("data")[0].GetProperty("cantidadActivos").GetInt32() == 1, "No se utilizó el conteo agregado");
    Check(categoryList.GetProperty("data")[0].GetProperty("variableControl").GetString() == "Kilometraje"
        && categoryDetail.GetProperty("data").GetProperty("variableControl").GetString() == "Kilometraje",
        "Categorías: falta el kilometraje en el listado o detalle.");
    Check(categoryDetail.GetProperty("data").GetProperty("cantidadActivos").GetInt32() == 1, "Conteo incorrecto en detalle");
    var updated = await Write(HttpMethod.Put, $"api/CategoriasActivo/{categoryId}", new {
        IdCategoriaActivo = 999, Nombre = "Pickups", Descripcion = "Descripción actualizada", IntervaloMantenimientoKilometros = 200, MargenAvisoKilometros = 20 }, 200);
    Check(updated.GetProperty("data").GetProperty("idCategoriaActivo").GetInt32() == categoryId, "El mapeo cambió la clave");
    Check(updated.GetProperty("data").GetProperty("activos").GetArrayLength() == 1, "El mapeo eliminó relaciones");
    var readUpdated = await Get($"api/CategoriasActivo/{categoryId}", 200);
    Check(readUpdated.GetProperty("data").GetProperty("descripcion").GetString() == "Descripción actualizada", "No se guardó la actualización");
    Check(readUpdated.GetProperty("data").GetProperty("variableControl").GetString() == "Kilometraje"
        && readUpdated.GetProperty("data").GetProperty("intervaloMantenimientoKilometros").GetDecimal() == 200
        && readUpdated.GetProperty("data").GetProperty("margenAvisoKilometros").GetDecimal() == 20,
        "Categorías: la edición no conservó la variable o no guardó los límites de la regla.");
    await Write(HttpMethod.Delete, $"api/CategoriasActivo/{categoryId}", null, 409);
    await Write(HttpMethod.Put, "api/CategoriasActivo/999", new {
        Nombre = "No existe", Descripcion = "Categoría inexistente", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 404);
    var emptyCategory = await Write(HttpMethod.Post, "api/CategoriasActivo", new {
        Nombre = "Sin activos", Descripcion = "Categoría vacía", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 201);
    var emptyId = emptyCategory.GetProperty("data").GetProperty("idCategoriaActivo").GetInt32();
    await Write(HttpMethod.Put, $"api/CategoriasActivo/{emptyId}", new {
        Nombre = "Pickups", Descripcion = "Nombre duplicado", IntervaloMantenimientoKilometros = 100, MargenAvisoKilometros = 10 }, 409);
    var emptyList = await Get("api/CategoriasActivo", 200);
    Check(emptyList.GetProperty("data").EnumerateArray().Single(c => c.GetProperty("idCategoriaActivo").GetInt32() == emptyId)
        .GetProperty("cantidadActivos").GetInt32() == 0, "Una categoría sin grupo debe tener conteo cero");
    await Write(HttpMethod.Delete, $"api/CategoriasActivo/{emptyId}", null, 200);
    await Get($"api/CategoriasActivo/{emptyId}", 404);
    await Write(HttpMethod.Delete, $"api/CategoriasActivo/{emptyId}", null, 404);

    await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new { IdActivo = 0, Motivo = "corto" }, 400);
    await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new {
        IdActivo = 999, IdTipoMantenimiento = 1, Motivo = "Solicitud de prueba", Prioridad = "Alta" }, 404);
    await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new {
        IdActivo = 3, IdTipoMantenimiento = 2, Motivo = "Solicitud de prueba", Prioridad = "Alta" }, 404);
    await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new {
        IdActivo = 2, IdTipoMantenimiento = 1, Motivo = "Solicitud de prueba", Prioridad = "Alta" }, 409);
    await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new {
        IdActivo = 2, IdTipoMantenimiento = 2, Motivo = "Solicitud de emergencia", Prioridad = "Critica" }, 201);
    var order = await Write(HttpMethod.Post, "api/OrdenesMantenimiento", new {
        IdActivo = 1, IdTipoMantenimiento = 1, Motivo = "Solicitud de prueba", Prioridad = "Alta",
        IdEstadoOrden = 99, IdUsuarioSolicitante = 999 }, 201);
    Check(order.GetProperty("data").GetProperty("idEstadoOrden").GetInt32() == 1, "El cliente pudo imponer el estado inicial");
    Check(order.GetProperty("data").GetProperty("nombreEstadoOrden").GetString() == "Solicitada", "Estado inicial incorrecto");
    Check(order.GetProperty("data").GetProperty("idUsuarioSolicitante").GetInt32() == 1,
        "La orden aceptó IdUsuarioSolicitante del cuerpo en vez del claim sub");
    Check(typeof(OrdenMantenimientoCreateDto).GetProperty("IdUsuarioSolicitante") is null,
        "El DTO de entrada todavía expone IdUsuarioSolicitante");

    // Verifica los seeders sin DbContext: clave requerida y almacenamiento mediante hash.
    var seedMethods = new[] {
        typeof(MasterSeeder).GetMethod("CreateAdmin", BindingFlags.NonPublic | BindingFlags.Static)!,
        typeof(MasterSeeder).Assembly.GetType("P.Infraestructure.Data.Seed.DemoData")!
            .GetMethod("Personal", BindingFlags.Public | BindingFlags.Static)!
    };
    foreach (var method in seedMethods)
    {
        foreach (var missing in new string?[] { null, "", "   " })
        {
            var rejected = false;
            try { method.Invoke(null, [missing]); }
            catch (TargetInvocationException error) when (error.InnerException is InvalidOperationException) { rejected = true; }
            Check(rejected, "El seeder permitió una contraseña ausente");
        }
        var password = Guid.NewGuid().ToString("N");
        var result = method.Invoke(null, [password]);
        var users = result is Usuario singleUser ? new[] { singleUser } : (IEnumerable<Usuario>)result!;
        var hashes = users.Select(user => user.PasswordHash).ToArray();
        foreach (var hash in hashes)
        {
            Check(BCrypt.Net.BCrypt.Verify(password, hash), "El seeder no usó la contraseña configurada");
            Check(Regex.IsMatch(hash, @"^\$2[aby]\$12\$"), "El seeder no generó un hash BCrypt con costo 12");
            Check(hash.Length == 60, "El hash BCrypt no tiene la longitud esperada");
        }
        Check(hashes.Distinct(StringComparer.Ordinal).Count() == hashes.Length,
            "BCrypt reutilizó el mismo hash para usuarios con igual contraseña");
    }

    // Verifica la generación y firma del JWT sin iniciar sesión ni consultar la base de datos.
    var jwtKey = Convert.ToBase64String(Guid.NewGuid().ToByteArray().Concat(Guid.NewGuid().ToByteArray()).ToArray());
    const string jwtIssuer = "ProyectoWeb2Vehicular.API";
    const string jwtAudience = "ProyectoWeb2Vehicular.Frontend";
    var tokenService = new JwtTokenService(jwtKey, jwtIssuer, jwtAudience, 60);
    var tokenStartedAt = DateTime.UtcNow;
    var (token, expiresAt) = tokenService.CreateToken(2, "abogantes", "Andrea Bogantes", "Gestor de Flota");
    var tokenHandler = new JsonWebTokenHandler { MapInboundClaims = false };
    var validation = await tokenHandler.ValidateTokenAsync(token, new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    });
    Check(validation.IsValid, $"El JWT generado no superó la validación: {validation.Exception?.Message}");
    Check(validation.ClaimsIdentity?.FindFirst("sub")?.Value == "2", "El JWT no contiene IdUsuario en sub");
    Check(validation.ClaimsIdentity?.FindFirst("name")?.Value == "abogantes", "El JWT no contiene el login");
    Check(validation.ClaimsIdentity?.FindFirst("fullName")?.Value == "Andrea Bogantes", "El JWT no contiene NombreCompleto");
    Check(validation.ClaimsIdentity?.FindFirst("role")?.Value == "Gestor de Flota", "El JWT no contiene el rol");
    Check(!string.IsNullOrWhiteSpace(validation.ClaimsIdentity?.FindFirst("jti")?.Value), "El JWT no contiene jti");
    Check(expiresAt >= tokenStartedAt.AddMinutes(59) && expiresAt <= DateTime.UtcNow.AddMinutes(60),
        "El JWT no respeta los 60 minutos de vigencia");

    async Task<JsonElement> Login(object credentials, int expectedStatus)
    {
        using var response = await anonymousClient.PostAsJsonAsync("api/Auth/login", credentials);
        var content = await response.Content.ReadAsStringAsync();
        Check((int)response.StatusCode == expectedStatus,
            $"Login: esperaba {expectedStatus}, recibió {(int)response.StatusCode}: {content}");
        return JsonDocument.Parse(content).RootElement.Clone();
    }

    var validLogin = await Login(new { login = "  abogantes  ", password = FakeUsuarioRepository.ValidPassword }, 200);
    var loginData = validLogin.GetProperty("data");
    var loginToken = loginData.GetProperty("token").GetString()!;
    Check(loginData.GetProperty("tokenType").GetString() == "Bearer", "El login no indicó Bearer");
    Check(loginData.GetProperty("idUsuario").GetInt32() == 2, "El login devolvió otro usuario");
    Check(loginData.GetProperty("rol").GetString() == "Coordinador/Técnico", "El login devolvió otro rol");
    Check(!validLogin.ToString().Contains("password", StringComparison.OrdinalIgnoreCase),
        "El login expuso la contraseña o su hash");

    var wrongPassword = await Login(new { login = "abogantes", password = "incorrecta" }, 401);
    var missingUser = await Login(new { login = "nadie", password = FakeUsuarioRepository.ValidPassword }, 401);
    var inactiveUser = await Login(new { login = "inactivo", password = FakeUsuarioRepository.ValidPassword }, 401);
    Check(wrongPassword.GetProperty("detail").GetString() == missingUser.GetProperty("detail").GetString()
        && missingUser.GetProperty("detail").GetString() == inactiveUser.GetProperty("detail").GetString(),
        "El login permite distinguir contraseña incorrecta, usuario ausente o inactivo");
    var incompleteLogin = await Login(new { login = "abogantes" }, 400);
    Check(incompleteLogin.GetProperty("errores").TryGetProperty("Password", out _),
        "El login incompleto no indicó que falta Password");
    Check(!logs.Entries.Any(entry => entry.Message.Contains(FakeUsuarioRepository.ValidPassword, StringComparison.Ordinal)),
        "La contraseña apareció en los logs");

    using (var response = await anonymousClient.GetAsync("api/Auth/me"))
    {
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Check((int)response.StatusCode == 401, "GET api/Auth/me sin token no respondió 401");
        Check(body.GetProperty("codigo").GetString() == "AUTENTICACION_REQUERIDA",
            "El 401 no usa el código de autenticación");
        Check(!string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()), "El 401 no incluye traceId");
        Check(response.Headers.WwwAuthenticate.Any(value => value.Scheme == "Bearer"),
            "El 401 no incluye WWW-Authenticate: Bearer");
    }

    using (var request = new HttpRequestMessage(HttpMethod.Get, "api/Auth/me"))
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", loginToken);
        using var response = await client.SendAsync(request);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Check((int)response.StatusCode == 200, "GET api/Auth/me rechazó un token válido");
        Check(body.GetProperty("data").GetProperty("idUsuario").GetString() == "2", "El claim sub no se leyó");
        Check(body.GetProperty("data").GetProperty("login").GetString() == "abogantes", "El claim name no se leyó");
        Check(body.GetProperty("data").GetProperty("rol").GetString() == "Coordinador/Técnico", "El claim role no se leyó");
    }
    using (var request = new HttpRequestMessage(HttpMethod.Get, "api/Auth/me"))
    {
        var tokenParts = loginToken.Split('.');
        tokenParts[1] = (tokenParts[1][0] == 'A' ? 'B' : 'A') + tokenParts[1][1..];
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", string.Join('.', tokenParts));
        using var response = await anonymousClient.SendAsync(request);
        Check((int)response.StatusCode == 401, "GET api/Auth/me aceptó un token alterado");
    }

    var openapi = await anonymousClient.GetStringAsync("openapi/v1.json");
    Check(openapi.Contains("traceId") && openapi.Contains("totalRecords") && openapi.Contains("pageNumber"), "OpenAPI no describe el nuevo contrato");
    using (var document = JsonDocument.Parse(openapi))
    {
        var paths = document.RootElement.GetProperty("paths");
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");
        var orderCreateProperties = schemas.GetProperty("OrdenMantenimientoCreateDto").GetProperty("properties");
        var orderDetailProperties = schemas.GetProperty("OrdenMantenimientoDetailDto").GetProperty("properties");
        Check(!orderCreateProperties.TryGetProperty("idUsuarioSolicitante", out _),
            "OpenAPI todavía permite enviar IdUsuarioSolicitante en una orden");
        Check(orderDetailProperties.TryGetProperty("idUsuarioSolicitante", out _),
            "OpenAPI dejó de mostrar el solicitante en la respuesta de la orden");
        Check(orderDetailProperties.TryGetProperty("accionesDisponibles", out _),
            "OpenAPI no documenta las acciones disponibles de la orden");
        var documentedOperations = 0;
        foreach (var path in paths.EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                if (operation.Name is not ("get" or "post" or "put" or "patch" or "delete"))
                    continue;

                documentedOperations++;
                Check(operation.Value.TryGetProperty("summary", out var summary)
                    && !string.IsNullOrWhiteSpace(summary.GetString()),
                    $"Falta resumen en {operation.Name.ToUpperInvariant()} {path.Name}");
            }
        }
        Check(documentedOperations >= 105, "OpenAPI no contiene las operaciones esperadas");
    }
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Inicio ")), "Falta log de inicio");
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Fin ")), "Falta log de éxito");
    await ActivoChecks.RunAsync(client, app.Services, imageDirectory, Check);
    await TecnicoChecks.RunAsync(client, app.Services, personal, Check);
    await TecnicosChecks.RunAsync(client, app.Services, personal, Check);
    await RepuestoChecks.RunAsync(client, app.Services, inventario, Check);
    await RepuestosChecks.RunAsync(client, app.Services, inventario, Check);
    await UsuariosChecks.RunAsync(anonymousClient, app.Services, usuarios, testTokenService, Check);
    await SeguridadChecks.RunAsync(anonymousClient, actions, testTokenService, testJwtKey, testJwtIssuer, testJwtAudience, Check);
    await TecnicosElegiblesChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await AsignacionTecnicosChecks.RunAsync(anonymousClient, app.Services, personal, testTokenService, Check);
    await HorasTecnicosChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await CostosTecnicosChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await TransicionesOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await EjecucionCancelacionChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await RepuestosOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await ReanudarOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await ConsultaRepuestosOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await CompletarOrdenChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    MaquinaEstadosOrdenChecks.Run(Check);
    await PreventivoChecks.RunAsync(anonymousClient, testTokenService, Check);
    await CicloPreventivoChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await ReporteHistorialChecks.RunAsync(anonymousClient, app.Services, testTokenService, Check);
    await DashboardChecks.RunAsync(anonymousClient, app.Services, inventario, testTokenService, Check);
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Registradas ")
        && log.Message.Contains("horas del técnico")), "Registro de horas sin log de éxito.");
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Técnico ")
        && log.Message.Contains("asignado a la orden")), "Asignación sin log de éxito.");
    Console.WriteLine($"OK: {checks} comprobaciones; {getActions.Length} consultas y {actions.Length - getActions.Length} escrituras, matriz 401/403 por rol, validaciones, errores 400/404/405/409/500, imágenes, estados, técnicos/especialidades, repuestos/proveedores, usuarios, logs y OpenAPI. Sin base de datos.");
}
finally
{
    await app.StopAsync();
    foreach (var file in Directory.GetFiles(imageDirectory)) File.Delete(file);
    Directory.Delete(imageDirectory);
}

public class FakeRepository : DispatchProxy
{
    public static int Calls;
    private OrdenMantenimiento? _createdOrder;
    public IReadOnlyList<TecnicoEspecialidad> TecnicosElegibles { get; set; } = [];
    public List<OrdenTecnico> Asignaciones { get; } = [];
    public List<HistorialEstadoOrden> HistorialOrdenes { get; } = [];
    public List<HistorialEstadoActivo> HistorialActivos { get; } = [];
    public List<DetalleRepuestoOrden> RepuestosConsumidos { get; } = [];
    public List<RepuestoPendienteOrden> RepuestosPendientes { get; } = [];
    public Repuesto? RepuestoParaUso { get; set; }
    public bool ConflictoAsignacion { get; set; }
    public bool ConflictoHoras { get; set; }
    public bool ExisteOtraOrdenActiva { get; set; }
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        Interlocked.Increment(ref Calls);
        var resultType = method!.ReturnType.GetGenericArguments()[0];
        object? value = null;
        if (resultType == typeof(int) || resultType == typeof(int?)) value = 12;
        else if (resultType == typeof(Dictionary<int, int>)) value = new Dictionary<int, int>();
        else if (resultType == typeof(bool)) value = false;
        else if (resultType == typeof(ResultadoCambioEstadoActivo)) value = ResultadoCambioEstadoActivo.NoEncontrado;
        else if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
            value = Array.CreateInstance(resultType.GetGenericArguments()[0], 0);
        else if (resultType == typeof(Activo) && method.Name == "GetByIdAsync")
        {
            var id = (int)args![0]!;
            if (id == 2) throw new BusinessValidationException("Dato de negocio inválido.", new Dictionary<string, string[]> { ["Nombre"] = ["Requerido"] });
            if (id == 3) throw new ConflictException("El código ya está registrado.");
            if (id == 4) throw new ResourceNotFoundException("No se encontró el activo.");
            if (id == 5) throw new InvalidOperationException("detalle-interno");
            if (id == 1) value = new Activo { IdActivo = 1, Nombre = "Activo de prueba",
                CategoriaActivo = new CategoriaActivo { Nombre = "Categoría" }, EstadoActivo = new EstadoActivo { Nombre = "Operativo" } };
        }
        if (method.DeclaringType == typeof(IOrdenMantenimientoRepository))
        {
            if (method.Name == "BuscarAsync")
            {
                var orden = _createdOrder;
                var coincide = orden is not null
                    && (args![0] is not int estado || orden.IdEstadoOrden == estado)
                    && (args[1] is not int activo || orden.IdActivo == activo)
                    && (args[4] is not int solicitante || orden.IdUsuarioSolicitante == solicitante)
                    && (args[7] is not DateTime desde || orden.FechaSolicitud >= desde)
                    && (args[8] is not DateTime hastaExclusiva || orden.FechaSolicitud < hastaExclusiva)
                    && (args[6] is not true || orden.EstadoOrden.Nombre is EstadosOrden.Solicitada
                        or EstadosOrden.Aprobada or EstadosOrden.EnEjecucion or EstadosOrden.EnEsperaDeRepuesto);
                IReadOnlyList<OrdenMantenimiento> pagina = coincide && (int)args![2]! == 1 ? [orden!] : [];
                value = (pagina, coincide ? 1 : 0);
            }
            if (method.Name == "GetEstadoActivoParaSolicitudAsync")
                value = (int)args![0]! switch
                {
                    1 => "Operativo",
                    2 => "En Mantenimiento",
                    3 => "Dado de Baja",
                    _ => null
                };
            if (method.Name == "GetTipoMantenimientoAsync" && (int)args![0]! is 1 or 2)
            {
                var tipo = (int)args[0]!;
                value = new TipoMantenimiento { IdTipoMantenimiento = tipo, Modalidad = tipo == 1 ? "Correctivo" : "Emergencia" };
            }
            if (method.Name == "UsuarioExistsAsync")
                value = (int)args![0]! is 1 or 2 or 3;
            if (method.Name == "GetIdEstadoPorNombreAsync")
                value = (int?)((string)args![0]! switch
                {
                    EstadosOrden.Solicitada => 1,
                    EstadosOrden.Diagnosticada => 2,
                    EstadosOrden.EnEjecucion => 3,
                    EstadosOrden.Completada => 4,
                    EstadosOrden.Aprobada => 5,
                    EstadosOrden.EnEsperaDeRepuesto => 6,
                    EstadosOrden.Rechazada => 7,
                    EstadosOrden.Cancelada => 8,
                    _ => null
                });
            if (method.Name == "GetIdEstadoActivoPorNombreAsync")
                value = (int?)((string)args![0]! switch
                {
                    "Operativo" => 1,
                    "En Mantenimiento" => 2,
                    "Fuera de Servicio" => 3,
                    "Dado de Baja" => 4,
                    _ => null
                });
            if (method.Name == "TieneOtraOrdenActivaAsync")
                value = ExisteOtraOrdenActiva;
            if (method.Name == "AddAsync")
            {
                _createdOrder = (OrdenMantenimiento)args![0]!;
                _createdOrder.IdOrdenMantenimiento = 13;
                _createdOrder.Activo = new Activo { IdActivo = _createdOrder.IdActivo, IdEstadoActivo = 1,
                    Codigo = "ACT-TEST", Nombre = "Equipo", CategoriaActivo = new CategoriaActivo { Nombre = "Pickups" },
                    EstadoActivo = new EstadoActivo { IdEstadoActivo = 1, Nombre = "Operativo" } };
                _createdOrder.TipoMantenimiento = new TipoMantenimiento { Nombre = "Preventivo", IdEspecialidadRequerida = 1 };
                _createdOrder.IdEstadoOrden = 1;
                _createdOrder.EstadoOrden = new EstadoOrden { IdEstadoOrden = 1, Nombre = EstadosOrden.Solicitada };
                _createdOrder.UsuarioSolicitante = new Usuario { NombreCompleto = "Usuario de prueba" };
                value = _createdOrder;
            }
            if (method.Name == "GetByIdAsync" && (int)args![0]! == _createdOrder?.IdOrdenMantenimiento)
                value = _createdOrder;
            if (method.Name == "GetForTransitionAsync" && (int)args![0]! == _createdOrder?.IdOrdenMantenimiento)
                value = _createdOrder;
            if (method.Name == "GetRepuestoParaUsoAsync"
                && (int)args![0]! == RepuestoParaUso?.IdRepuesto)
                value = RepuestoParaUso;
            if (method.Name == "GetRepuestosPendientesAsync")
                value = RepuestosPendientes
                    .Where(item => item.IdOrdenMantenimiento == (int)args![0]!
                        && item.Estado == "Pendiente")
                    .OrderBy(item => item.IdRepuestoPendienteOrden)
                    .ToArray();
            if (method.Name == "GuardarTransicionAsync")
            {
                var orden = (OrdenMantenimiento)args![0]!;
                var historial = (HistorialEstadoOrden)args[1]!;
                historial.IdHistorialEstadoOrden = HistorialOrdenes.Select(item => item.IdHistorialEstadoOrden).DefaultIfEmpty().Max() + 1;
                HistorialOrdenes.Add(historial);
                if (args.Length > 2 && args[2] is HistorialEstadoActivo historialActivo)
                {
                    historialActivo.IdHistorialEstadoActivo = HistorialActivos
                        .Select(item => item.IdHistorialEstadoActivo).DefaultIfEmpty().Max() + 1;
                    HistorialActivos.Add(historialActivo);
                }
                orden.EstadoOrden = new EstadoOrden
                {
                    IdEstadoOrden = orden.IdEstadoOrden,
                    Nombre = orden.IdEstadoOrden switch
                    {
                        1 => EstadosOrden.Solicitada,
                        2 => EstadosOrden.Diagnosticada,
                        3 => EstadosOrden.EnEjecucion,
                        4 => EstadosOrden.Completada,
                        5 => EstadosOrden.Aprobada,
                        6 => EstadosOrden.EnEsperaDeRepuesto,
                        7 => EstadosOrden.Rechazada,
                        8 => EstadosOrden.Cancelada,
                        _ => throw new InvalidOperationException("Estado de prueba desconocido.")
                    }
                };
                orden.Activo.EstadoActivo = new EstadoActivo
                {
                    IdEstadoActivo = orden.Activo.IdEstadoActivo,
                    Nombre = orden.Activo.IdEstadoActivo switch
                    {
                        1 => "Operativo",
                        2 => "En Mantenimiento",
                        3 => "Fuera de Servicio",
                        4 => "Dado de Baja",
                        _ => throw new InvalidOperationException("Estado de activo de prueba desconocido.")
                    }
                };
                value = orden;
            }
            if (method.Name == "RegistrarRepuestoConsumidoAsync")
            {
                var cantidad = (decimal)args![2]!;
                if (RepuestoParaUso is null || RepuestoParaUso.StockActual < cantidad)
                    throw new P.Domain.Exceptions.StockInsuficienteException(
                        RepuestoParaUso?.StockActual ?? 0m, cantidad);
                var repuesto = RepuestoParaUso;
                var anterior = repuesto.StockActual;
                repuesto.StockActual -= cantidad;
                _createdOrder!.RepuestosUtilizados ??= new RepuestosUtilizados
                {
                    IdRepuestosUtilizados = 1,
                    IdOrdenMantenimiento = _createdOrder.IdOrdenMantenimiento,
                    FechaRegistro = DateTime.UtcNow
                };
                var detalle = new DetalleRepuestoOrden
                {
                    IdDetalleRepuestoOrden = RepuestosConsumidos.Count + 1,
                    IdRepuestosUtilizados = _createdOrder.RepuestosUtilizados.IdRepuestosUtilizados,
                    IdRepuesto = (int)args[1]!,
                    Cantidad = cantidad,
                    CostoUnitarioAplicado = (decimal)args[3]!,
                    FechaUso = DateTime.UtcNow
                };
                _createdOrder.RepuestosUtilizados.DetallesRepuestoOrden.Add(detalle);
                RepuestosConsumidos.Add(detalle);
                value = (detalle, new CambioStock(repuesto.IdRepuesto, repuesto.Codigo, repuesto.Nombre,
                    anterior, repuesto.StockActual, repuesto.StockMinimo, repuesto.StockMinimo));
            }
            if (method.Name == "RegistrarRepuestoPendienteAsync")
            {
                var orden = (OrdenMantenimiento)args![0]!;
                var pendiente = (RepuestoPendienteOrden)args[1]!;
                var historial = (HistorialEstadoOrden)args[2]!;
                pendiente.IdRepuestoPendienteOrden = RepuestosPendientes.Count + 1;
                historial.IdHistorialEstadoOrden = HistorialOrdenes.Count + 1;
                RepuestosPendientes.Add(pendiente);
                HistorialOrdenes.Add(historial);
                orden.EstadoOrden = new EstadoOrden
                {
                    IdEstadoOrden = orden.IdEstadoOrden,
                    Nombre = EstadosOrden.EnEsperaDeRepuesto
                };
                value = pendiente;
            }
            if (method.Name == "ReanudarConPendientesAsync")
            {
                var orden = (OrdenMantenimiento)args![0]!;
                var costos = (IReadOnlyDictionary<int, decimal>)args[1]!;
                var historial = (HistorialEstadoOrden)args[2]!;
                var pendientes = RepuestosPendientes.Where(item =>
                    item.IdOrdenMantenimiento == orden.IdOrdenMantenimiento
                    && item.Estado == "Pendiente").ToArray();
                foreach (var grupo in pendientes.GroupBy(item => item.IdRepuesto))
                {
                    var requerido = grupo.Sum(item => item.CantidadPendiente);
                    var repuesto = grupo.First().Repuesto;
                    if (repuesto.StockActual < requerido)
                        throw new P.Domain.Exceptions.StockInsuficienteException(
                            repuesto.StockActual, requerido);
                }
                orden.RepuestosUtilizados ??= new RepuestosUtilizados
                {
                    IdRepuestosUtilizados = 1,
                    IdOrdenMantenimiento = orden.IdOrdenMantenimiento,
                    FechaRegistro = DateTime.UtcNow
                };
                foreach (var pendiente in pendientes)
                {
                    var detalle = new DetalleRepuestoOrden
                    {
                        IdDetalleRepuestoOrden = RepuestosConsumidos.Count + 1,
                        IdRepuestosUtilizados = orden.RepuestosUtilizados.IdRepuestosUtilizados,
                        IdRepuesto = pendiente.IdRepuesto,
                        Cantidad = pendiente.CantidadPendiente,
                        CostoUnitarioAplicado = costos[pendiente.IdRepuesto],
                        FechaUso = DateTime.UtcNow
                    };
                    orden.RepuestosUtilizados.DetallesRepuestoOrden.Add(detalle);
                    RepuestosConsumidos.Add(detalle);
                    pendiente.Estado = "Atendido";
                }
                var cambios = new List<CambioStock>();
                foreach (var grupo in pendientes.GroupBy(item => item.IdRepuesto))
                {
                    var repuesto = grupo.First().Repuesto;
                    var anterior = repuesto.StockActual;
                    repuesto.StockActual -= grupo.Sum(item => item.CantidadPendiente);
                    cambios.Add(new CambioStock(repuesto.IdRepuesto, repuesto.Codigo, repuesto.Nombre,
                        anterior, repuesto.StockActual, repuesto.StockMinimo, repuesto.StockMinimo));
                }
                historial.IdHistorialEstadoOrden = HistorialOrdenes.Count + 1;
                HistorialOrdenes.Add(historial);
                orden.EstadoOrden = new EstadoOrden
                {
                    IdEstadoOrden = orden.IdEstadoOrden,
                    Nombre = EstadosOrden.EnEjecucion
                };
                value = cambios;
            }
            if (method.Name == "GetTecnicosElegiblesAsync")
            {
                if ((int)args![0]! != _createdOrder?.IdOrdenMantenimiento
                    || (int)args[1]! != _createdOrder.TipoMantenimiento.IdEspecialidadRequerida)
                    throw new InvalidOperationException("Elegibles: no se consultó la orden y su especialidad requerida.");
                value = TecnicosElegibles.Where(te => !Asignaciones.Any(ot =>
                    ot.IdOrdenMantenimiento == (int)args![0]! && ot.IdTecnico == te.IdTecnico)).ToArray();
            }
            if (method.Name == "TieneTecnicoAsignadoAsync")
                value = Asignaciones.Any(ot => ot.IdOrdenMantenimiento == (int)args![0]! && ot.IdTecnico == (int)args[1]!);
            if (method.Name == "GetTecnicosAsignadosAsync")
                value = Asignaciones.Where(ot => ot.IdOrdenMantenimiento == (int)args![0]!)
                    .OrderBy(ot => ot.Tecnico.NombreCompleto).ThenBy(ot => ot.IdTecnico).ToArray();
            if (method.Name == "RegistrarHorasAsync" && !ConflictoHoras && _createdOrder?.EstadoOrden.Nombre == "En Ejecución")
            {
                var asignacion = Asignaciones.SingleOrDefault(ot =>
                    ot.IdOrdenMantenimiento == (int)args![0]! && ot.IdTecnico == (int)args[1]!);
                if (asignacion is not null) asignacion.HorasTrabajadas += (decimal)args![2]!;
                value = asignacion;
            }
            if (method.Name == "AsignarTecnicoAsync")
            {
                if (ConflictoAsignacion)
                    throw new Microsoft.EntityFrameworkCore.DbUpdateException("Conflicto de clave compuesta simulado.");
                var asignacion = (OrdenTecnico)args![0]!;
                Asignaciones.Add(asignacion);
                value = asignacion;
            }
        }
        return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [value]);
    }
}

public sealed class FakeUsuarioRepository : IUsuarioRepository
{
    public const string ValidPassword = "PruebaJwt123*";
    public FakeUsuarioRepository()
    {
        _usuarios["admin"] = new Usuario { IdUsuario = 1, IdRol = 1, NombreCompleto = "Administrador", Login = "admin", Activo = true };
    }

    private readonly Dictionary<string, Usuario> _usuarios = new(StringComparer.OrdinalIgnoreCase)
    {
        ["abogantes"] = new Usuario
        {
            IdUsuario = 2,
            IdRol = 2,
            NombreCompleto = "Andrea Bogantes",
            Login = "abogantes",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(ValidPassword, workFactor: 12),
            Activo = true
        },
        ["inactivo"] = new Usuario
        {
            IdUsuario = 99,
            IdRol = 3,
            NombreCompleto = "Usuario Inactivo",
            Login = "inactivo",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(ValidPassword, workFactor: 12),
            Activo = false
        }
    };

    public Task<Usuario?> GetByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        _usuarios.TryGetValue(login, out var usuario);
        return Task.FromResult(usuario is null ? null : usuario with { });
    }

    public Task<string?> GetRoleNameAsync(int idRol, CancellationToken cancellationToken = default)
        => Task.FromResult<string?>(idRol switch
        {
            1 => "Administrador",
            2 => "Coordinador/Técnico",
            3 => "Solicitante/Consulta",
            _ => null
        });

    public async Task<IReadOnlyList<Rol>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = new List<Rol>();
        foreach (var id in new[] { 1, 2, 3 })
            roles.Add(new Rol { IdRol = id, Nombre = (await GetRoleNameAsync(id, cancellationToken))! });
        return roles;
    }

    public async Task<IReadOnlyList<Usuario>> GetAllAsync(int? idRol = null, bool? activo = null, CancellationToken cancellationToken = default)
    {
        var result = new List<Usuario>();
        foreach (var usuario in _usuarios.Values.Where(u => (!idRol.HasValue || u.IdRol == idRol) && (!activo.HasValue || u.Activo == activo)))
        {
            var copy = usuario with { Rol = new Rol { IdRol = usuario.IdRol, Nombre = (await GetRoleNameAsync(usuario.IdRol))! } };
            result.Add(copy);
        }
        return result.OrderBy(u => u.IdUsuario).ToArray();
    }

    public async Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => (await GetAllAsync(cancellationToken: cancellationToken)).SingleOrDefault(u => u.IdUsuario == id);

    public Task<bool> LoginExisteAsync(string login, int? excluirId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(_usuarios.Values.Any(u => u.IdUsuario != excluirId && string.Equals(u.Login, login.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyDictionary<int, bool>> GetActividadAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyDictionary<int, bool>>(_usuarios.Values.Where(u => ids.Contains(u.IdUsuario))
            .ToDictionary(u => u.IdUsuario, u => u.OrdenesSolicitadas.Any() || u.LecturasUsoRegistradas.Any()
                || u.HistorialesEstadoActivo.Any() || u.HistorialesEstadoOrden.Any()));

    public Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default)
    {
        entity.IdUsuario = _usuarios.Values.Max(u => u.IdUsuario) + 1;
        _usuarios.Add(entity.Login, entity with { });
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default)
    {
        var old = _usuarios.Values.SingleOrDefault(u => u.IdUsuario == entity.IdUsuario);
        if (old is null) return Task.FromResult(false);
        _usuarios.Remove(old.Login);
        _usuarios.Add(entity.Login, entity with { });
        return Task.FromResult(true);
    }

    public Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken cancellationToken = default)
    {
        var usuario = _usuarios.Values.SingleOrDefault(u => u.IdUsuario == id);
        if (usuario is null) return Task.FromResult(false);
        usuario.Activo = activo;
        return Task.FromResult(true);
    }

    public Task ActualizarUltimoAccesoAsync(int id, DateTime fecha, CancellationToken cancellationToken = default)
    {
        var usuario = _usuarios.Values.Single(u => u.IdUsuario == id);
        usuario.FechaUltimoAcceso = fecha;
        return Task.CompletedTask;
    }
}

public sealed class CapturedLogs : ILoggerProvider
{
    public ConcurrentQueue<(LogLevel Level, string Message, Exception? Exception)> Entries { get; } = new();
    public ILogger CreateLogger(string categoryName) => new CapturedLogger(this);
    public void Dispose() { }
    private sealed class CapturedLogger(CapturedLogs owner) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => owner.Entries.Enqueue((level, formatter(state, exception), exception));
    }
}
