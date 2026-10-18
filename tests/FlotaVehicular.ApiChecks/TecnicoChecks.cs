using System.Net.Http.Json;
using System.Text.Json;
using FlotaVehicular.API.Configuration;
using FlotaVehicular.API.Controllers;
using FlotaVehicular.API.Middleware;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Implementation;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.ApiChecks;

internal static class TecnicoChecks
{
    public static async Task RunAsync()
    {
        string suffix = Guid.NewGuid().ToString("N");
        string connection = $"Server=(localdb)\\MSSQLLocalDB;Database=FlotaTecnicos_Check_{suffix};Integrated Security=true;TrustServerCertificate=true";
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options;
        await using var setup = new AppDbContext(options);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        var logs = new RegistroDePrueba();
        builder.Logging.AddProvider(logs);
        builder.Services.AddApiControllers().AddApplicationPart(typeof(TecnicoController).Assembly);
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connection));
        builder.Services.AddScoped<ITecnicoRepository, TecnicoRepository>();
        builder.Services.AddScoped<ITecnicoService, TecnicoService>();
        builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
        builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();
        await using var app = builder.Build();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.MapControllers();
        app.MapOpenApi();
        int checks = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("FAIL: " + name);
            checks++;
            Console.WriteLine("PASS TEC: " + name);
        }

        try
        {
            await setup.Database.MigrateAsync();
            await app.StartAsync();
            string address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(address) };
            async Task<JsonElement> Request(HttpMethod method, string path, int status, object? data = null)
            {
                using var request = new HttpRequestMessage(method, path) { Content = data == null ? null : JsonContent.Create(data) };
                using var response = await client.SendAsync(request);
                string body = await response.Content.ReadAsStringAsync();
                if ((int)response.StatusCode != status)
                    foreach (var log in logs.Entries.Where(e => e.Level == LogLevel.Error)) Console.WriteLine(log.Text);
                Check((int)response.StatusCode == status, $"{method} {path}: {status}" + ((int)response.StatusCode == status ? "" : body));
                if (status == 204) { Check(body == "", "204 sin cuerpo"); return default; }
                var json = JsonDocument.Parse(body).RootElement.Clone();
                if (status >= 400)
                {
                    Check(json.TryGetProperty("code", out _) && json.TryGetProperty("timestamp", out _) && json.TryGetProperty("traceId", out _),
                        "Formato uniforme de error");
                    string trace = json.GetProperty("traceId").GetString()!;
                    Check(logs.Entries.Any(e => e.Level == LogLevel.Warning && e.Text.Contains(trace)), "TraceId registrado en Warning");
                }
                if (status == 201) Check(response.Headers.Location != null, "201 con Location");
                return json;
            }

            // Especialidades
            var mecanica = await Request(HttpMethod.Post, "/api/especialidades", 201,
                new { nombre = "Mecánica automotriz", descripcion = "Motores y transmisión" });
            int idMecanica = mecanica.GetProperty("idEspecialidad").GetInt32();
            Check(idMecanica > 0 && mecanica.GetProperty("cantidadTecnicos").GetInt32() == 0,
                "Especialidad creada con ID de SQL y sin técnicos");
            await Request(HttpMethod.Post, "/api/especialidades", 400, new { nombre = "   ", descripcion = "x" });
            await Request(HttpMethod.Post, "/api/especialidades", 409, new { nombre = "mecánica automotriz", descripcion = (string?)null });
            var electrica = await Request(HttpMethod.Post, "/api/especialidades", 201, new { nombre = "Electricidad", descripcion = (string?)null });
            int idElectrica = electrica.GetProperty("idEspecialidad").GetInt32();
            await Request(HttpMethod.Get, "/api/especialidades/99999", 404);
            await Request(HttpMethod.Put, "/api/especialidades/99999", 404, new { nombre = "X", descripcion = (string?)null });
            await Request(HttpMethod.Put, $"/api/especialidades/{idElectrica}", 200,
                new { nombre = "Electricidad del automóvil", descripcion = "Sistemas eléctricos" });
            await Request(HttpMethod.Put, $"/api/especialidades/{idElectrica}", 409, new { nombre = "MECÁNICA AUTOMOTRIZ", descripcion = (string?)null });

            // Técnicos
            object CreateTecnico(string nombre, string id, bool disponible = true) => new
            {
                nombreCompleto = nombre, identificacion = id, contacto = nombre + "@taller.cr",
                disponibilidad = disponible, tarifaPorHora = 8500.50m
            };
            await Request(HttpMethod.Post, "/api/tecnicos", 400,
                new { nombreCompleto = "", identificacion = "12", disponibilidad = true, tarifaPorHora = 0 });
            var tecnico = await Request(HttpMethod.Post, "/api/tecnicos", 201, CreateTecnico("Carlos Ramírez Solano", "1-1234-5678", true));
            int idTecnico = tecnico.GetProperty("idTecnico").GetInt32();
            Check(idTecnico > 0 && tecnico.GetProperty("cantidadEspecialidades").GetInt32() == 0, "Técnico creado con ID de SQL");
            Check(tecnico.GetProperty("disponibilidad").GetBoolean(), "Disponibilidad persistida");
            await Request(HttpMethod.Post, "/api/tecnicos", 409, CreateTecnico("Otro", "1-1234-5678"));
            var ocupado = await Request(HttpMethod.Post, "/api/tecnicos", 201, CreateTecnico("Ana Jiménez Vargas", "2-2345-6789", false));
            int idOcupado = ocupado.GetProperty("idTecnico").GetInt32();

            // Asociar especialidades (N:N con nivel de certificación y fecha)
            await Request(HttpMethod.Post, $"/api/tecnicos/{idTecnico}/especialidades", 404,
                new { idEspecialidad = 99999, nivelCertificacion = "Alto", fechaDesde = "2022-03-01" });
            var asociado = await Request(HttpMethod.Post, $"/api/tecnicos/{idTecnico}/especialidades", 200,
                new { idEspecialidad = idMecanica, nivelCertificacion = "Avanzado", fechaDesde = "2022-03-01" });
            Check(asociado.GetProperty("cantidadEspecialidades").GetInt32() == 1, "Cantidad de especialidades calculada");
            var esp = asociado.GetProperty("especialidades")[0];
            Check(esp.GetProperty("nombre").GetString() == "Mecánica automotriz" &&
                esp.GetProperty("nivelCertificacion").GetString() == "Avanzado", "Detalle de especialidad asociada");
            Check(esp.GetProperty("antiguedadAnios").GetInt32() >= 4, "Antigüedad calculada desde la fecha");
            await Request(HttpMethod.Post, $"/api/tecnicos/{idTecnico}/especialidades", 409,
                new { idEspecialidad = idMecanica, nivelCertificacion = "Básico", fechaDesde = "2023-01-01" });
            await Request(HttpMethod.Post, $"/api/tecnicos/{idTecnico}/especialidades", 200,
                new { idEspecialidad = idElectrica, nivelCertificacion = "Intermedio", fechaDesde = "2024-06-15" });

            // Filtros
            var disponibles = await Request(HttpMethod.Get, "/api/tecnicos?disponibilidad=true", 200);
            Check(disponibles.GetArrayLength() == 1 && disponibles[0].GetProperty("idTecnico").GetInt32() == idTecnico,
                "Filtro por disponibilidad");
            var porEspecialidad = await Request(HttpMethod.Get, $"/api/tecnicos?idEspecialidad={idElectrica}", 200);
            Check(porEspecialidad.GetArrayLength() == 1 && porEspecialidad[0].GetProperty("cantidadEspecialidades").GetInt32() == 2,
                "Filtro por especialidad y conteo");
            var sinCoincidencia = await Request(HttpMethod.Get, $"/api/tecnicos?disponibilidad=false&idEspecialidad={idMecanica}", 200);
            Check(sinCoincidencia.GetArrayLength() == 0, "Filtro combinado sin coincidencias");

            // Detalle de especialidad con sus técnicos
            var detalleEsp = await Request(HttpMethod.Get, $"/api/especialidades/{idMecanica}", 200);
            Check(detalleEsp.GetProperty("cantidadTecnicos").GetInt32() == 1, "Especialidad con conteo de técnicos");
            var tec = detalleEsp.GetProperty("tecnicos")[0];
            Check(tec.GetProperty("nombreCompleto").GetString() == "Carlos Ramírez Solano" &&
                tec.GetProperty("nivelCertificacion").GetString() == "Avanzado" &&
                tec.GetProperty("disponibilidad").GetBoolean(), "Detalle de especialidad con técnicos resueltos");

            // Actualización
            await Request(HttpMethod.Get, "/api/tecnicos/99999", 404);
            await Request(HttpMethod.Put, "/api/tecnicos/99999", 404, CreateTecnico("X", "3-3456-7890"));
            var actualizado = await Request(HttpMethod.Put, $"/api/tecnicos/{idOcupado}", 200, CreateTecnico("Ana Jiménez Vargas", "2-2345-6789", true));
            Check(actualizado.GetProperty("disponibilidad").GetBoolean(), "Actualización de técnico persistida");
            await Request(HttpMethod.Put, $"/api/tecnicos/{idOcupado}", 409, CreateTecnico("X", "1-1234-5678"));

            // Reglas de eliminación
            await Request(HttpMethod.Delete, $"/api/especialidades/{idMecanica}", 409);
            await Request(HttpMethod.Delete, $"/api/tecnicos/{idTecnico}/especialidades/99999", 404);
            var desasociado = await Request(HttpMethod.Delete, $"/api/tecnicos/{idTecnico}/especialidades/{idMecanica}", 200);
            Check(desasociado.GetProperty("cantidadEspecialidades").GetInt32() == 1, "Desasociación reduce la cantidad");

            await Request(HttpMethod.Delete, $"/api/tecnicos/{idTecnico}", 409);
            await Request(HttpMethod.Delete, $"/api/tecnicos/{idTecnico}/especialidades/{idElectrica}", 200);
            await Request(HttpMethod.Delete, $"/api/tecnicos/{idTecnico}", 204);
            await Request(HttpMethod.Get, $"/api/tecnicos/{idTecnico}", 404);
            await Request(HttpMethod.Delete, $"/api/especialidades/{idMecanica}", 204);
            await Request(HttpMethod.Delete, $"/api/especialidades/{idElectrica}", 204);

            // OpenAPI documentado
            var openApi = await Request(HttpMethod.Get, "/openapi/v1.json", 200);
            var paths = openApi.GetProperty("paths");
            foreach (var (path, verbs) in new[] {
                ("/api/tecnicos", new[] { "get", "post" }),
                ("/api/tecnicos/{id}", new[] { "get", "put", "delete" }),
                ("/api/tecnicos/{id}/especialidades", new[] { "post" }),
                ("/api/tecnicos/{id}/especialidades/{idEspecialidad}", new[] { "delete" }),
                ("/api/especialidades", new[] { "get", "post" }),
                ("/api/especialidades/{id}", new[] { "get", "put", "delete" }) })
                foreach (var verb in verbs)
                    Check(paths.GetProperty(path).GetProperty(verb).TryGetProperty("summary", out _), $"OpenAPI {verb} {path}");
            Check(!setup.Database.HasPendingModelChanges(), "Modelo sincronizado con migraciones");
            Console.WriteLine($"OK: {checks} comprobaciones de técnicos con HTTP y SQL Server real.");
        }
        finally
        {
            await app.StopAsync();
            await setup.Database.EnsureDeletedAsync();
            Console.WriteLine("Base temporal de técnicos eliminada.");
        }
    }
}
