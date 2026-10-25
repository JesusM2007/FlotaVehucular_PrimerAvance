using FlotaVehicular.API.Handlers;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Implementation;
using FlotaVehicular.Infrastructure.Interfaces;
using FlotaVehicular.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlotaVehicular.Application.Mapper;
using Scalar.AspNetCore;
using Microsoft.Extensions.FileProviders;
using Mapster;
using MapsterMapper;
using Serilog;
using Serilog.Events;
using FlotaVehicular.Infrastructure.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// SERILOG
builder.Services.AddSerilog((services, logConfig) => logConfig
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command",
        builder.Environment.IsDevelopment()
            ? LogEventLevel.Information
            : LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/serilog-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        fileSizeLimitBytes: 10_485_760,
        rollOnFileSizeLimit: true,
        shared: true));

// Add services to the container.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(entry => entry.Value!.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(error => error.ErrorMessage)
                        .ToArray());

            var result = Result<Dictionary<string, string[]>>
                .Failure(
                    400,
                    "Bad Request",
                    "Uno o más datos no son válidos.");

            result.Data = errors;

            return new BadRequestObjectResult(result);
        };
    });

// MANEJO GLOBAL DE ERRORES
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


MapsterConfig.RegisterMaps();

var config = TypeAdapterConfig.GlobalSettings;

builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, ServiceMapper>();
builder.Services.AddMapster();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "Flota Vehicular API",
            Version = "v1",
            Description = "API para la gestión de vehículos, categorías, técnicos, especialidades, proveedores, repuestos y órdenes de mantenimiento."
        };

        return Task.CompletedTask;
    });
});

// Pattern Dependency Injection
// Categorías
builder.Services.AddScoped<ICategoriaActivoRepository, CategoriaActivoRepository>();
builder.Services.AddScoped<ICategoriaActivoService, CategoriaActivoService>();

//vehiculo
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();

//vehiculo image storage
var imageRoot = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "vehiculos");
builder.Services.AddSingleton<IVehiculoImageStorage>(new VehiculoImageStorage(imageRoot));

//proveedor
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();

//repuesto
builder.Services.AddScoped<IRepuestoRepository, RepuestoRepository>();
builder.Services.AddScoped<IRepuestoService, RepuestoService>();
// mantenimiento
builder.Services.AddScoped< IOrdenMantenimientoRepository,OrdenMantenimientoRepository>();
builder.Services.AddScoped<IOrdenMantenimientoService,OrdenMantenimientoService>();
//Tecnico
builder.Services.AddScoped<ITecnicoRepository, TecnicoRepository>();
builder.Services.AddScoped<ITecnicoService, TecnicoService>();
//Especialidades
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();

var esDesarrollo = builder.Environment.IsDevelopment();

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))

    .UseSeeding((context, _) =>
    {
        if (esDesarrollo)
            DevelopmentSeeder.Seed(context);
    })

    .UseAsyncSeeding(async (context, _, ct) =>
    {
        if (esDesarrollo)
            await DevelopmentSeeder.SeedAsync(context, ct);
 }));

var app = builder.Build();

// LOGS DE PETICIONES Y MANEJO DE EXCEPCIONES
app.UseSerilogRequestLogging();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

Directory.CreateDirectory(imageRoot);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageRoot),
    RequestPath = "/imagenes/vehiculos",
    OnPrepareResponse = context => context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff"
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options
    .WithTitle("Flota Vehicular API"));
}

app.UseAuthorization();

app.MapControllers();

app.Run();
