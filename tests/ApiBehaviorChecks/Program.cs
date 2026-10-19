using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Domain.Entities;
using P.Domain.Exceptions;
using P.Infraestructure.Interfaces;
using ProyectoMaquinaIndustrial.Configuration;
using ProyectoMaquinaIndustrial.Controllers;

// Este host no ejecuta Program.cs de la API ni registra AppDbContext.
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:0");
var logs = new CapturedLogs();
builder.Logging.ClearProviders();
builder.Logging.AddProvider(logs);
builder.Services.AddApiControllers().AddApplicationPart(typeof(ActivoController).Assembly);
builder.Services.AddOpenApi();
MapsterConfig.Configure();
builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
builder.Services.AddScoped<IMapper, ServiceMapper>();
foreach (var contract in typeof(IActivoRepository).Assembly.GetTypes()
    .Where(type => type.IsInterface && !type.ContainsGenericParameters && type.Name.EndsWith("Repository")))
    builder.Services.AddSingleton(contract, DispatchProxy.Create(contract, typeof(FakeRepository)));
foreach (var contract in typeof(IActivoService).Assembly.GetTypes()
    .Where(type => type.IsInterface && !type.ContainsGenericParameters && type.Name.EndsWith("Service")))
{
    var implementation = typeof(ActivoService).Assembly.GetType("P.Application.Implementation." + contract.Name[1..])!;
    builder.Services.AddScoped(contract, implementation);
}
await using var app = builder.Build();
app.UseApiErrorHandling();
app.MapControllers();
app.MapOpenApi();
await app.StartAsync();
try
{
    var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    using var client = new HttpClient { BaseAddress = new Uri(address) };
    int checks = 0;
    void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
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
        return body;
    }

    var actions = app.Services.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
        .OfType<ControllerActionDescriptor>().Where(a => a.ControllerTypeInfo.Assembly == typeof(ActivoController).Assembly).ToArray();
    Check(actions.Length == 129, $"Se modificaron las rutas existentes: {actions.Length}");
    foreach (var action in actions)
    {
        var path = Regex.Replace(action.AttributeRouteInfo!.Template!, @"\{([^}:]+)(?::[^}]+)?\}", match =>
            match.Groups[1].Value switch { "pageNumber" => "1", "pageSize" => "10", "price" => "0", var id when id.StartsWith("id") => "999", _ => "prueba" });
        var status = action.MethodInfo.Name == "GetByIdAsync" ? 404 : 200;
        var body = await Get(path, status);
        if (status == 404)
            Check(body.GetProperty("codigo").GetString() == "NO_ENCONTRADO", "Código de recurso ausente");
        if (action.MethodInfo.Name == "GetPaginationAsync")
        {
            Check(body.GetProperty("totalRecords").GetInt32() == 12, "TotalRecords incorrecto");
            Check(body.GetProperty("totalPages").GetInt32() == 2, "TotalPages incorrecto");
        }
    }
    var detail = await Get("api/Activo/1", 200);
    Check(detail.GetProperty("data").GetProperty("idActivo").GetInt32() == 1, "El DTO no se mapeó");
    var empty = await Get("api/Activo", 200);
    Check(empty.GetProperty("data").GetArrayLength() == 0, "El listado vacío debe ser []");
    var count = await Get("api/Activo/Count", 200);
    Check(count.GetProperty("data").GetInt32() == 12, "Se perdió el contador");
    var exists = await Get("api/Activo/prueba/exists", 200);
    Check(!exists.GetProperty("data").GetBoolean(), "Se perdió el booleano false");

    foreach (var path in new[] { "api/Activo/0", "api/Activo/-1", "api/Activo/by-categoria-activo/0",
        "api/Activo/pagination/0/10", "api/Activo/pagination/1/0", "api/Activo/pagination/1/101",
        "api/Activo/pagination/2147483647/100", "api/Activo/%20/Name", "api/Activo/-1/PriceHigher" })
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
        var body = await Get($"api/Activo/{id}", status);
        var trace = body.GetProperty("traceId").GetString()!;
        Check(logs.Entries.Any(log => log.Level == (status == 500 ? LogLevel.Error : LogLevel.Warning)
            && log.Exception is not null && log.Message.Contains(trace)), "Excepción sin log correlacionado");
        if (status == 500) Check(!body.ToString().Contains("detalle-interno"), "Se filtró información interna");
    }
    await Get("api/ruta-inexistente", 404);
    using (var response = await client.PostAsync("api/Activo", null))
    {
        Check((int)response.StatusCode == 405, "Verbo inválido no devuelve 405");
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Check(body.GetProperty("status").GetInt32() == 405 && body.TryGetProperty("traceId", out _), "405 sin contrato uniforme");
    }
    using (var scope = app.Services.CreateScope())
    {
        var service = scope.ServiceProvider.GetRequiredService<IActivoService>();
        var calls = FakeRepository.Calls;
        var invalid = await service.GetPaginationAsync(int.MaxValue, 100);
        Check(!invalid.IsSuccess && invalid.Status == 400 && FakeRepository.Calls == calls, "Paginación inválida directa al servicio");
    }
    var openapi = await client.GetStringAsync("openapi/v1.json");
    Check(openapi.Contains("traceId") && openapi.Contains("totalRecords") && openapi.Contains("pageNumber"), "OpenAPI no describe el nuevo contrato");
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Inicio ")), "Falta log de inicio");
    Check(logs.Entries.Any(log => log.Level == LogLevel.Information && log.Message.StartsWith("Fin ")), "Falta log de éxito");
    Console.WriteLine($"OK: {checks} comprobaciones; 129 acciones, validaciones, errores 400/404/405/409/500, logs y OpenAPI. Sin base de datos.");
}
finally { await app.StopAsync(); }

public class FakeRepository : DispatchProxy
{
    public static int Calls;
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        Interlocked.Increment(ref Calls);
        var resultType = method!.ReturnType.GetGenericArguments()[0];
        object? value = null;
        if (resultType == typeof(int)) value = 12;
        else if (resultType == typeof(bool)) value = false;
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
        return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [value]);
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
