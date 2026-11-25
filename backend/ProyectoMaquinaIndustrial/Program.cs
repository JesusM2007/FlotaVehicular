using P.Infraestructure.Interfaces;
using Mapster;
using Microsoft.OpenApi;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using P.Application.Implementation;
using ProyectoMaquinaIndustrial.Handlers;
using Serilog;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Infraestructure.Data;
using P.Infraestructure.Data.Seed;
using P.Infraestructure.Implementation;
using ProyectoMaquinaIndustrial.Configuration;
using Scalar.AspNetCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using P.Domain.DTO.PatternResult;
using ProyectoMaquinaIndustrial;
using ProyectoMaquinaIndustrial.Realtime;

var builder = WebApplication.CreateBuilder(args);

// Kestrel no anuncia el servidor en las respuestas HTTP.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// Add services to the container.

builder.Services.AddApiControllers();
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddSingleton<INotificadorStock, NotificadorStockSignalR>();
var isDevelopment = builder.Environment.IsDevelopment();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info = new OpenApiInfo
    {
        Title = "Sistema de Gestión de Mantenimiento de Activos API",
        Version = "v1",
        Description = "API para la gestión de mantenimiento de una flota vehicular. Todas las respuestas siguen el contrato Result<T> con isSuccess, status, title, detail, data y traceId."
    };
    return Task.CompletedTask;
}));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSerilog((services, logConfig) => logConfig
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command",
        isDevelopment ? Serilog.Events.LogEventLevel.Information : Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/serilog-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14,
        fileSizeLimitBytes: 10_485_760, rollOnFileSizeLimit: true, shared: true,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] ({SourceContext}) {Message:lj}{NewLine}{Exception}"));

// Pattern Dependency Injection
builder.Services.AddTransient<ICategoriaActivoRepository, CategoriaActivoRepository>();
builder.Services.AddTransient<ICategoriaActivoService, CategoriaActivoService>();
builder.Services.AddTransient<IActivoRepository, ActivoRepository>();
builder.Services.AddTransient<IActivoService, ActivoService>();
builder.Services.AddTransient<IReporteRepository, ReporteRepository>();
builder.Services.AddTransient<IReporteService, ReporteService>();
builder.Services.AddTransient<IEstadoActivoRepository, EstadoActivoRepository>();
builder.Services.AddTransient<IEstadoActivoService, EstadoActivoService>();
builder.Services.AddTransient<ITecnicoRepository, TecnicoRepository>();
builder.Services.AddTransient<ITecnicoService, TecnicoService>();
builder.Services.AddTransient<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddTransient<IEspecialidadService, EspecialidadService>();
builder.Services.AddTransient<IRepuestoRepository, RepuestoRepository>();
builder.Services.AddTransient<IRepuestoService, RepuestoService>();
builder.Services.AddTransient<IProveedorRepository, ProveedorRepository>();
builder.Services.AddTransient<IProveedorService, ProveedorService>();
builder.Services.AddTransient<ITipoMantenimientoRepository, TipoMantenimientoRepository>();
builder.Services.AddTransient<ITipoMantenimientoService, TipoMantenimientoService>();
builder.Services.AddTransient<IOrdenMantenimientoRepository, OrdenMantenimientoRepository>();
builder.Services.AddTransient<IOrdenMantenimientoService, OrdenMantenimientoService>();
builder.Services.AddTransient<IEstadoOrdenRepository, EstadoOrdenRepository>();
builder.Services.AddTransient<IEstadoOrdenService, EstadoOrdenService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// La llave de firma se guarda en User Secrets; los demás valores viven en appsettings.json.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Falta el secreto Jwt:Key. Configúrelo con dotnet user-secrets.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;
var jwtMinutes = builder.Configuration.GetValue<int>("Jwt:ExpirationMinutes");
builder.Services.AddSingleton<IJwtTokenService>(
    new JwtTokenService(jwtKey, jwtIssuer, jwtAudience, jwtMinutes));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ApiConfiguration.LeerTokenStockHub,
            OnTokenValidated = ApiConfiguration.ValidateJwtUser,
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = "Bearer";
                var result = Result<object>.Failure(
                    401,
                    "Unauthorized",
                    "Debe iniciar sesión: el token no se envió, es inválido o está vencido.",
                    "AUTENTICACION_REQUERIDA");
                result.TraceId = context.HttpContext.TraceIdentifier;
                await context.Response.WriteAsJsonAsync(result);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                var result = Result<object>.Failure(
                    403,
                    "Forbidden",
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

var adminPassword = builder.Configuration["Seed:AdminPassword"];
var demoPassword = builder.Configuration["Seed:DemoPassword"];
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Configura ConnectionStrings:DefaultConnection en User Secrets o en una variable de entorno.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
        // Los seeders NO se ejecutan solos: corren dentro de Migrate/MigrateAsync,
        // que es lo que se dispara al final de este Program (ver mas abajo).
        // Las herramientas de EF (dotnet ef database update) usan la version sincrona.
        .UseSeeding((context, _) =>
        {
            MasterSeeder.Seed(context, adminPassword);
            if (isDevelopment)
            {
                DevelopmentSeeder.Seed(context, demoPassword);
            }
        })
        // La aplicacion (Database.MigrateAsync) usa la version asincrona.
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await MasterSeeder.SeedAsync(context, adminPassword, cancellationToken);
            if (isDevelopment)
            {
                await DevelopmentSeeder.SeedAsync(context, demoPassword, cancellationToken);
            }
        })
);


// Mapster: Pattern Mapper 
// https://code-maze.com/mapster-aspnetcore-introduction/
// 1. Trigger custom configurations 
MapsterConfig.Configure();
// 2. Grab global settings or create a new config instance
var config = TypeAdapterConfig.GlobalSettings;
// 3. Register Mapster into the Service Collection. It can use it with D.I.
builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, ServiceMapper>();
builder.Services.AddMapster();

// Imágenes de activos: mismo servicio de almacenamiento local que Product en ERP10.
var activoImagesPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "imagenes", "activos");
builder.Services.AddSingleton<IFileStorageService>(new LocalFileStorageService(activoImagesPath));


var app = builder.Build();

// Se registran antes de los demás middlewares para incluirlos también en errores.
app.UseApiSecurityHeaders();

// ---------------------------------------------------------------------
// ARRANQUE EN ENTORNO LIMPIO
// Aplica las migraciones pendientes y, al hacerlo, dispara los seeders
// declarados en UseSeeding/UseAsyncSeeding. Es lo que permite levantar el
// proyecto contra una base de datos vacia y encontrarla sembrada.
// ---------------------------------------------------------------------
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Arranque");

    await context.Database.MigrateAsync();

    logger.LogInformation(
        "Base de datos lista. Migraciones aplicadas y seeders ejecutados. TraceId: {TraceId}",
        System.Diagnostics.Activity.Current?.TraceId.ToString() ?? "inicio-aplicacion");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference(options => options
        .WithTitle("Sistema de Gestión de Flota Vehicular API")
        .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Fetch))
        .AllowAnonymous();
}

app.UseSerilogRequestLogging();
app.UseExceptionHandler();

// Traduce las respuestas HTTP sin cuerpo al contrato Result<T>.
app.UseApiErrorHandling();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(activoImagesPath),
    RequestPath = "/imagenes/activos"
});

var origenesStock = new WebSocketOptions();
foreach (var origen in app.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    origenesStock.AllowedOrigins.Add(origen);
app.UseWhen(context => context.Request.Path == StockHub.Ruta,
    branch => branch.UseWebSockets(origenesStock));
app.UseCors(ApiConfiguration.FrontendCorsPolicy);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<StockHub>(StockHub.Ruta, opciones => opciones.CloseOnAuthenticationExpiration = true)
    .RequireCors(ApiConfiguration.StockHubCorsPolicy);

app.Run();
