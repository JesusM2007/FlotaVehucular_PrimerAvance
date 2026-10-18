using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using FlotaVehicular.API.Configuration;
using FlotaVehicular.API.Controllers;
using FlotaVehicular.API.Middleware;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Implementation;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace FlotaVehicular.ApiChecks;

internal static class VehiculoChecks
{
    public static async Task RunAsync()
    {
        string suffix = Guid.NewGuid().ToString("N");
        string connection = $"Server=(localdb)\\MSSQLLocalDB;Database=FlotaVehiculos_Check_{suffix};Integrated Security=true;TrustServerCertificate=true";
        string imageRoot = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "FlotaVehiculos_Check_" + suffix));
        Directory.CreateDirectory(imageRoot);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options;
        await using var setup = new AppDbContext(options);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        var logs = new RegistroDePrueba();
        builder.Logging.AddProvider(logs);
        builder.Services.AddApiControllers().AddApplicationPart(typeof(VehiculoController).Assembly);
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connection));
        builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
        builder.Services.AddScoped<IVehiculoService, VehiculoService>();
        builder.Services.AddScoped<ICategoriaActivoRepository, CategoriaActivoRepository>();
        builder.Services.AddScoped<ICategoriaActivoService, CategoriaActivoService>();
        builder.Services.AddSingleton<IVehiculoImageStorage>(new VehiculoImageStorage(imageRoot));
        await using var app = builder.Build();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        using var files = new PhysicalFileProvider(imageRoot);
        app.UseStaticFiles(new StaticFileOptions { FileProvider = files, RequestPath = "/imagenes/vehiculos" });
        app.MapControllers();
        app.MapOpenApi();
        int checks = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("FAIL: " + name);
            checks++;
            Console.WriteLine("PASS VEH: " + name);
        }

        try
        {
            await setup.Database.MigrateAsync();
            await app.StartAsync();
            string address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
            async Task<JsonElement> Request(HttpMethod method, string path, int status, object? data = null, HttpContent? content = null)
            {
                using var request = new HttpRequestMessage(method, path) { Content = content ?? (data == null ? null : JsonContent.Create(data)) };
                using var response = await client.SendAsync(request);
                string body = await response.Content.ReadAsStringAsync();
                if ((int)response.StatusCode != status)
                    foreach (var log in logs.Entries.Where(e => e.Level == LogLevel.Error)) Console.WriteLine(log.Text);
                Check((int)response.StatusCode == status, $"{method} {path}: {status}" + ((int)response.StatusCode == status ? "" : body));
                if (status == 204) { Check(body == "", "204 sin cuerpo"); return default; }
                var json = JsonDocument.Parse(body).RootElement.Clone();
                if (status >= 400)
                {
                    Check(json.TryGetProperty("code", out _) && json.TryGetProperty("timestamp", out _), "Formato uniforme de error");
                    string trace = json.GetProperty("traceId").GetString()!;
                    Check(logs.Entries.Any(e => e.Level == LogLevel.Warning && e.Text.Contains(trace)), "TraceId registrado en Warning");
                }
                if (status == 201) Check(response.Headers.Location != null, "201 con Location");
                return json;
            }

            var category = await Request(HttpMethod.Post, "/api/categorias", 201,
                new { nombre = "Transporte", intervaloKm = 10000, intervaloDias = 90 });
            int catId = category.GetProperty("idCategoria").GetInt32();
            VehiculoCreateDto Vehicle(string code = "BUS-001", string plate = "BUS001") => new()
            {
                Codigo = code, Placa = plate, Nombre = "Bus de pasajeros", Marca = "Mercedes-Benz", Modelo = "Sprinter",
                Anio = 2024, IdCategoria = catId, Criticidad = "Alta", FechaAdquisicion = DateTime.UtcNow.Date.AddYears(-2),
                KilometrajeActual = 10000, UltimoKilometrajeMantenimiento = 5000, ValorReferencia = 25000000
            };
            var invalid = Vehicle(); invalid.KilometrajeActual = -1;
            var error = await Request(HttpMethod.Post, "/api/vehiculos", 400, invalid);
            Check(error.GetProperty("errors").EnumerateObject().Any(), "Validación por campos");
            invalid = Vehicle(); invalid.FechaAdquisicion = DateTime.UtcNow.AddDays(2);
            await Request(HttpMethod.Post, "/api/vehiculos", 400, invalid);
            invalid = Vehicle(); invalid.UltimoKilometrajeMantenimiento = 20000;
            await Request(HttpMethod.Post, "/api/vehiculos", 400, invalid);
            invalid = Vehicle(); invalid.IdCategoria = 99999;
            await Request(HttpMethod.Post, "/api/vehiculos", 400, invalid);
            var overpost = JsonSerializer.SerializeToNode(Vehicle())!;
            overpost["Estado"] = "Dado de Baja";
            await Request(HttpMethod.Post, "/api/vehiculos", 400, overpost);
            var created = await Request(HttpMethod.Post, "/api/vehiculos", 201, Vehicle("bus-001", "bus001"));
            int id = created.GetProperty("idVehiculo").GetInt32();
            Check(id > 0 && created.GetProperty("estado").GetString() == "Operativo" &&
                created.GetProperty("codigo").GetString() == "BUS-001", "ID y estado del servidor, código normalizado");
            Check(created.GetProperty("antiguedadAnios").GetInt32() == 2 &&
                created.GetProperty("nombreCategoria").GetString() == "Transporte", "Antigüedad y categoría resuelta");
            await Request(HttpMethod.Post, "/api/vehiculos", 409, Vehicle("BUS-001", "BUS002"));
            await Request(HttpMethod.Post, "/api/vehiculos", 409, Vehicle("BUS-002", "BUS001"));
            await Request(HttpMethod.Get, "/api/vehiculos/99999", 404);
            await Request(HttpMethod.Get, "/api/vehiculos?estado=Desconocido", 400);
            var filtered = await Request(HttpMethod.Get, $"/api/vehiculos?idCategoria={catId}&estado=Operativo", 200);
            Check(filtered.GetArrayLength() == 1 && filtered[0].GetProperty("cantidadOrdenes").GetInt32() == 0, "Filtros y conteos de listado");
            filtered = await Request(HttpMethod.Get, "/api/vehiculos?idCategoria=99999", 200);
            Check(filtered.GetArrayLength() == 0, "Filtro sin coincidencias");

            byte[] png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");
            MultipartFormDataContent Upload(byte[] data, string name)
            {
                var form = new MultipartFormDataContent();
                form.Add(new ByteArrayContent(data), "Archivo", name);
                return form;
            }
            await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 400, content: Upload([], "vacio.png"));
            await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 400, content: Upload(png, "archivo.svg"));
            await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 400, content: Upload(png, "archivo.jpg"));
            await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 400, content: Upload(new byte[VehiculoService.MaxImageBytes + 1], "grande.png"));
            await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 400, content: new MultipartFormDataContent());
            var uploaded = await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 200, content: Upload(png, "foto.png"));
            string imageUrl = uploaded.GetProperty("imagenUrl").GetString()!;
            Check((await client.GetByteArrayAsync(imageUrl)).SequenceEqual(png), "Imagen accesible por URL");
            var replaced = await Request(HttpMethod.Post, $"/api/vehiculos/{id}/imagen", 200, content: Upload(png, "nueva.png"));
            string replacement = replaced.GetProperty("imagenUrl").GetString()!;
            Check(imageUrl != replacement && Directory.GetFiles(imageRoot).Length == 1 &&
                !File.Exists(Path.Combine(imageRoot, Path.GetFileName(imageUrl))), "Reemplazo elimina archivo anterior");

            var changed = Vehicle(); changed.Nombre = "Bus actualizado";
            await Request(HttpMethod.Put, $"/api/vehiculos/{id}", 200, changed);
            var detail = await Request(HttpMethod.Get, $"/api/vehiculos/{id}", 200);
            Check(detail.GetProperty("nombre").GetString() == "Bus actualizado" && detail.GetProperty("imagenUrl").GetString() == replacement,
                "Edición persiste nombre y conserva imagen");
            changed.KilometrajeActual = 9000;
            await Request(HttpMethod.Put, $"/api/vehiculos/{id}", 400, changed);

            setup.OrdenMantenimiento.Add(new OrdenMantenimiento
            {
                IdOrden = 1, IdVehiculo = id, NumeroOrden = "OM-001", TipoMantenimiento = "Preventivo",
                FechaSolicitud = DateTime.UtcNow, Prioridad = "Alta", EstadoActual = "Solicitada"
            });
            await setup.SaveChangesAsync();
            detail = await Request(HttpMethod.Get, $"/api/vehiculos/{id}", 200);
            Check(detail.GetProperty("cantidadOrdenes").GetInt32() == 1 &&
                detail.GetProperty("ordenes")[0].GetProperty("numeroOrden").GetString() == "OM-001", "Detalle con órdenes reales");
            await Request(HttpMethod.Delete, $"/api/vehiculos/{id}", 409);
            await Request(HttpMethod.Patch, $"/api/vehiculos/{id}/estado", 409, new { estado = "Fuera de Servicio" });
            await Request(HttpMethod.Patch, $"/api/vehiculos/{id}/estado", 400, new { estado = "Operativo" });
            await setup.OrdenMantenimiento.Where(o => o.IdOrden == 1).ExecuteUpdateAsync(s => s.SetProperty(o => o.EstadoActual, "Cerrada"));
            await Request(HttpMethod.Patch, $"/api/vehiculos/{id}/estado", 200, new { estado = "Fuera de Servicio" });
            await Request(HttpMethod.Delete, $"/api/vehiculos/{id}", 409);
            await Request(HttpMethod.Patch, $"/api/vehiculos/{id}/estado", 200, new { estado = "Dado de Baja" });

            var second = await Request(HttpMethod.Post, "/api/vehiculos", 201, Vehicle("BUS-002", "BUS002"));
            int secondId = second.GetProperty("idVehiculo").GetInt32();
            await Request(HttpMethod.Delete, $"/api/vehiculos/{secondId}", 204);
            detail = await Request(HttpMethod.Get, $"/api/vehiculos/{secondId}", 200);
            Check(!detail.GetProperty("activo").GetBoolean() && detail.GetProperty("estado").GetString() == "Dado de Baja" &&
                await setup.Vehiculo.AnyAsync(v => v.IdVehiculo == secondId), "Baja lógica conserva fila en SQL");
            await Request(HttpMethod.Put, $"/api/vehiculos/{secondId}", 409, Vehicle("BUS-002", "BUS002"));
            await Request(HttpMethod.Post, $"/api/vehiculos/{secondId}/imagen", 409, content: Upload(png, "baja.png"));

            await using (var firstContext = new AppDbContext(options))
            await using (var secondContext = new AppDbContext(options))
            {
                var firstRepo = new VehiculoRepository(firstContext);
                var secondRepo = new VehiculoRepository(secondContext);
                var first = (await firstRepo.GetByIdAsync(secondId))!.Vehiculo;
                var stale = (await secondRepo.GetByIdAsync(secondId))!.Vehiculo;
                first.Nombre = "Cambio concurrente";
                await firstRepo.UpdateAsync(first);
                bool conflict = false;
                try { stale.Nombre = "Cambio obsoleto"; await secondRepo.UpdateAsync(stale); }
                catch (DbUpdateConcurrencyException) { conflict = true; }
                Check(conflict, "RowVersion detecta actualización concurrente");
            }
            var openApi = await Request(HttpMethod.Get, "/openapi/v1.json", 200);
            var paths = openApi.GetProperty("paths");
            foreach (var (path, verbs) in new[] {
                ("/api/vehiculos", new[] { "get", "post" }), ("/api/vehiculos/{id}", new[] { "get", "put", "delete" }),
                ("/api/vehiculos/{id}/estado", new[] { "patch" }), ("/api/vehiculos/{id}/imagen", new[] { "post" }) })
                foreach (var verb in verbs)
                    Check(paths.GetProperty(path).GetProperty(verb).TryGetProperty("summary", out _), $"OpenAPI {verb} {path}");
            Check(!setup.Database.HasPendingModelChanges(), "Modelo sincronizado con migraciones");
            Console.WriteLine($"OK: {checks} comprobaciones de vehículos con HTTP, SQL Server y archivos reales.");
        }
        finally
        {
            await app.StopAsync();
            await setup.Database.EnsureDeletedAsync();
            files.Dispose();
            string expected = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "FlotaVehiculos_Check_" + suffix));
            if (imageRoot == expected && Directory.Exists(imageRoot)) Directory.Delete(imageRoot, true);
            Console.WriteLine("Base y archivos temporales de vehículos eliminados.");
        }
    }
}
