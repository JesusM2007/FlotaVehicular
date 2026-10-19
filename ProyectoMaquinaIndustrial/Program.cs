using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using P.Application.Implementation;
using P.Application.Interfaces;
using P.Application.Mapper;
using P.Infraestructure.Data;
using P.Infraestructure.Data.Seed;
using P.Infraestructure.Implementation;
using P.Infraestructure.Interfaces;
using ProyectoMaquinaIndustrial.Configuration;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApiControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Pattern Dependency Injection
builder.Services.AddTransient<ICategoriaActivoRepository, CategoriaActivoRepository>();
builder.Services.AddTransient<ICategoriaActivoService, CategoriaActivoService>();
builder.Services.AddTransient<IActivoRepository, ActivoRepository>();
builder.Services.AddTransient<IActivoService, ActivoService>();
builder.Services.AddTransient<ILecturaUsoActivoRepository, LecturaUsoActivoRepository>();
builder.Services.AddTransient<ILecturaUsoActivoService, LecturaUsoActivoService>();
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
builder.Services.AddTransient<IRepuestoPendienteOrdenRepository, RepuestoPendienteOrdenRepository>();
builder.Services.AddTransient<IRepuestoPendienteOrdenService, RepuestoPendienteOrdenService>();
builder.Services.AddTransient<IEstadoOrdenRepository, EstadoOrdenRepository>();
builder.Services.AddTransient<IEstadoOrdenService, EstadoOrdenService>();
builder.Services.AddTransient<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddTransient<IUsuarioService, UsuarioService>();
builder.Services.AddTransient<IHistorialEstadoActivoRepository, HistorialEstadoActivoRepository>();
builder.Services.AddTransient<IHistorialEstadoActivoService, HistorialEstadoActivoService>();
builder.Services.AddTransient<IHistorialEstadoOrdenRepository, HistorialEstadoOrdenRepository>();
builder.Services.AddTransient<IHistorialEstadoOrdenService, HistorialEstadoOrdenService>();

var adminPassword = builder.Configuration["Seed:AdminPassword"];
var demoPassword = builder.Configuration["Seed:DemoPassword"];
var isDevelopment = builder.Environment.IsDevelopment();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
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

// Rol: una sola registracion de por vida (Scoped), junto al resto de sus pares.
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IRolService, RolService>();

var app = builder.Build();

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
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Traduce las excepciones de negocio y los fallos inesperados al contrato Result<T>.
app.UseApiErrorHandling();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(activoImagesPath),
    RequestPath = "/imagenes/activos"
});

app.UseAuthorization();

app.MapControllers();

app.Run();
