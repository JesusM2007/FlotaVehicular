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
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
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
builder.Services.AddTransient<ITecnicoEspecialidadRepository, TecnicoEspecialidadRepository>();
builder.Services.AddTransient<ITecnicoEspecialidadService, TecnicoEspecialidadService>();
builder.Services.AddTransient<IRepuestoRepository, RepuestoRepository>();
builder.Services.AddTransient<IRepuestoService, RepuestoService>();
builder.Services.AddTransient<IProveedorRepository, ProveedorRepository>();
builder.Services.AddTransient<IProveedorService, ProveedorService>();
builder.Services.AddTransient<IRepuestoProveedorRepository, RepuestoProveedorRepository>();
builder.Services.AddTransient<IRepuestoProveedorService, RepuestoProveedorService>();
builder.Services.AddTransient<ITipoMantenimientoRepository, TipoMantenimientoRepository>();
builder.Services.AddTransient<ITipoMantenimientoService, TipoMantenimientoService>();
builder.Services.AddTransient<IOrdenMantenimientoRepository, OrdenMantenimientoRepository>();
builder.Services.AddTransient<IOrdenMantenimientoService, OrdenMantenimientoService>();
builder.Services.AddTransient<IOrdenTecnicoRepository, OrdenTecnicoRepository>();
builder.Services.AddTransient<IOrdenTecnicoService, OrdenTecnicoService>();
builder.Services.AddTransient<IRepuestosUtilizadosRepository, RepuestosUtilizadosRepository>();
builder.Services.AddTransient<IRepuestosUtilizadosService, RepuestosUtilizadosService>();
builder.Services.AddTransient<IDetalleRepuestoOrdenRepository, DetalleRepuestoOrdenRepository>();
builder.Services.AddTransient<IDetalleRepuestoOrdenService, DetalleRepuestoOrdenService>();
builder.Services.AddTransient<IRepuestoPendienteOrdenRepository, RepuestoPendienteOrdenRepository>();
builder.Services.AddTransient<IRepuestoPendienteOrdenService, RepuestoPendienteOrdenService>();
builder.Services.AddTransient<IEstadoOrdenRepository, EstadoOrdenRepository>();
builder.Services.AddTransient<IEstadoOrdenService, EstadoOrdenService>();
builder.Services.AddTransient<IRolRepository, RolRepository>();
builder.Services.AddTransient<IRolService, RolService>();
builder.Services.AddTransient<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddTransient<IUsuarioService, UsuarioService>();
builder.Services.AddTransient<IHistorialEstadoActivoRepository, HistorialEstadoActivoRepository>();
builder.Services.AddTransient<IHistorialEstadoActivoService, HistorialEstadoActivoService>();
builder.Services.AddTransient<IHistorialEstadoOrdenRepository, HistorialEstadoOrdenRepository>();
builder.Services.AddTransient<IHistorialEstadoOrdenService, HistorialEstadoOrdenService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        // Datos dinámicos en tiempo de seed (nunca HasData): MasterSeeder + demo solo en Development
        .UseSeeding((context, _) =>
        {
            MasterSeeder.Seed(context);
            if (builder.Environment.IsDevelopment())
            {
                DevelopmentSeeder.Seed(context);
            }
        })
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await MasterSeeder.SeedAsync(context, cancellationToken);
            if (builder.Environment.IsDevelopment())
            {
                await DevelopmentSeeder.SeedAsync(context, cancellationToken);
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
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IRolService, RolService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseAuthorization();

app.MapControllers();

app.Run();
