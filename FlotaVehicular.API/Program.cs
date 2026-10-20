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

var builder = WebApplication.CreateBuilder(args);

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


MapsterConfig.RegisterMaps();

var config = TypeAdapterConfig.GlobalSettings;

builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, ServiceMapper>();
builder.Services.AddMapster();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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
builder.Services.AddTransient<IProveedorRepository, ProveedorRepository>();
builder.Services.AddTransient<IProveedorService, ProveedorService>();

//repuesto
builder.Services.AddTransient<IRepuestoRepository, RepuestoRepository>();
builder.Services.AddTransient<IRepuestoService, RepuestoService>();

//Tecnico
builder.Services.AddScoped<ITecnicoRepository, TecnicoRepository>();
builder.Services.AddScoped<ITecnicoService, TecnicoService>();
//Especialidades
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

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
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
