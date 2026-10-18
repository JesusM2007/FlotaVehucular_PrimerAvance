using System.Net.Http.Json;
using System.Text.Json;
using FlotaVehicular.ApiChecks;
using FlotaVehicular.API.Configuration;
using FlotaVehicular.API.Controllers;
using FlotaVehicular.API.Middleware;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

if (args.Contains("--vehiculos"))
{
    await VehiculoChecks.RunAsync();
    return;
}
if (args.Contains("--tecnicos"))
{
    await TecnicoChecks.RunAsync();
    return;
}
if (args.Contains("--sql"))
{
    await SqlCategoryChecks.RunAsync();
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:0");
var logs = new RegistroDePrueba();
builder.Logging.ClearProviders();
builder.Logging.AddProvider(logs);
builder.Services.AddApiControllers().AddApplicationPart(typeof(CategoriasController).Assembly);
builder.Services.AddOpenApi();
var repository = new CategoriasRepositoryDePrueba();
builder.Services.AddSingleton<ICategoriaActivoRepository>(repository);
builder.Services.AddScoped<ICategoriaActivoService, CategoriaActivoService>();
await using var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();
app.MapOpenApi();
await app.StartAsync();

var address = app.Services.GetRequiredService<IServer>().Features
    .Get<IServerAddressesFeature>()!.Addresses.Single();
using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
int checks = 0;

void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    checks++;
    Console.WriteLine("PASS: " + name);
}

async Task<JsonElement> Request(HttpMethod method, string path, int expected, object? data = null)
{
    using var request = new HttpRequestMessage(method, path);
    if (data != null) request.Content = JsonContent.Create(data);
    using var response = await client.SendAsync(request);
    var text = await response.Content.ReadAsStringAsync();
    Check((int)response.StatusCode == expected, $"{method} {path} → {expected}" +
        ((int)response.StatusCode == expected ? "" : $"; respuesta recibida: {text}"));
    if (expected == 204)
    {
        Check(text.Length == 0, "204 sin cuerpo");
        return default;
    }
    var body = JsonDocument.Parse(text).RootElement.Clone();
    if (expected >= 400)
    {
        string traceId = body.GetProperty("traceId").GetString()!;
        Check(!string.IsNullOrWhiteSpace(traceId) && body.TryGetProperty("timestamp", out _) &&
            body.TryGetProperty("code", out _) && body.TryGetProperty("message", out _), "Formato de error completo");
        Check(logs.Entries.Any(e => e.Level == (expected == 500 ? LogLevel.Error : LogLevel.Warning)
            && e.Text.Contains(traceId)), "TraceId correlacionado con log de fallo");
    }
    if (expected == 201)
        Check(response.Headers.Location?.ToString().EndsWith("/" + body.GetProperty("idCategoria").GetInt32()) == true,
            "201 con Location del recurso creado");
    return body;
}

object Valid(string nombre) => new { nombre, descripcion = "Transporte de pasajeros", intervaloKm = 10000, intervaloDias = 90 };

try
{
    var empty = await Request(HttpMethod.Get, "/api/categorias", 200);
    Check(empty.GetArrayLength() == 0, "Listado vacío como arreglo");
    var invalid = await Request(HttpMethod.Post, "/api/categorias", 400, new { nombre = "   ", intervaloKm = 0, intervaloDias = -1 });
    Check(invalid.GetProperty("errors").EnumerateObject().Count() >= 3, "Validación por campo");
    await Request(HttpMethod.Post, "/api/categorias", 400, Valid(new string('A', 81)));
    await Request(HttpMethod.Post, "/api/categorias", 400,
        new { idCategoria = 999, nombre = "Inyección", intervaloKm = 1, intervaloDias = 1 });

    var created = await Request(HttpMethod.Post, "/api/categorias", 201, Valid("  Buses  "));
    int id = created.GetProperty("idCategoria").GetInt32();
    Check(id > 0 && created.GetProperty("nombre").GetString() == "Buses", "ID generado y nombre normalizado");
    Check(created.GetProperty("cantidadVehiculos").GetInt32() == 0, "Categoría nueva sin vehículos");
    await Request(HttpMethod.Post, "/api/categorias", 409, Valid("buses"));
    await Request(HttpMethod.Get, "/api/categorias/99999", 404);
    await Request(HttpMethod.Put, "/api/categorias/99999", 404, Valid("No existe"));
    await Request(HttpMethod.Delete, "/api/categorias/99999", 404);

    await Request(HttpMethod.Put, $"/api/categorias/{id}", 200, Valid("Buses"));
    await Request(HttpMethod.Put, $"/api/categorias/{id}", 400,
        new { nombre = "Buses", intervaloKm = 0, intervaloDias = 90 });
    var other = await Request(HttpMethod.Post, "/api/categorias", 201, Valid("Camiones"));
    await Request(HttpMethod.Put, $"/api/categorias/{id}", 409, Valid("Camiones"));

    repository.AsociarVehiculo(id);
    var detail = await Request(HttpMethod.Get, $"/api/categorias/{id}", 200);
    var vehicle = detail.GetProperty("vehiculos")[0];
    Check(detail.GetProperty("cantidadVehiculos").GetInt32() == 1 &&
        vehicle.GetProperty("codigo").GetString() == "BUS-010" &&
        vehicle.GetProperty("nombre").GetString() == "Mercedes-Benz Sprinter (BUS010)" &&
        vehicle.GetProperty("estado").GetString() == "Operativo", "Detalle con relación resuelta");
    var list = await Request(HttpMethod.Get, "/api/categorias", 200);
    Check(list[0].GetProperty("cantidadVehiculos").GetInt32() == 1, "Conteo en listado");
    await Request(HttpMethod.Delete, $"/api/categorias/{id}", 409);
    await Request(HttpMethod.Put, $"/api/categorias/{id}", 200, Valid("Microbuses"));
    var updated = await Request(HttpMethod.Get, $"/api/categorias/{id}", 200);
    Check(updated.GetProperty("nombre").GetString() == "Microbuses" &&
        updated.GetProperty("vehiculos").GetArrayLength() == 1, "Actualización conserva vehículos");
    int otherId = other.GetProperty("idCategoria").GetInt32();
    await Request(HttpMethod.Delete, $"/api/categorias/{otherId}", 204);
    await Request(HttpMethod.Get, $"/api/categorias/{otherId}", 404);

    repository.FallarConsulta = true;
    var failure = await Request(HttpMethod.Get, "/api/categorias", 500);
    Check(!failure.ToString().Contains("DETALLE_INTERNO_PRIVADO"), "500 sin detalles internos");
    repository.FallarConsulta = false;

    var openApi = await Request(HttpMethod.Get, "/openapi/v1.json", 200);
    var paths = openApi.GetProperty("paths");
    foreach (var (path, verbs) in new[] {
        ("/api/categorias", new[] { "get", "post" }),
        ("/api/categorias/{id}", new[] { "get", "put", "delete" }) })
        foreach (var verb in verbs)
        {
            var operation = paths.GetProperty(path).GetProperty(verb);
            Check(operation.TryGetProperty("summary", out _) &&
                operation.GetProperty("responses").TryGetProperty("500", out _), $"OpenAPI documenta {verb} {path}");
        }
    Check(logs.Entries.Any(e => e.Level == LogLevel.Information && e.Text.Contains($"Categoría {id} creada")),
        "Log de creación incluye identificador");
    Console.WriteLine($"OK: {checks} comprobaciones. HTTP real con repositorio de prueba; no verifica SQL Server.");
}
finally
{
    await app.StopAsync();
}
