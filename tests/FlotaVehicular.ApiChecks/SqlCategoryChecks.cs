using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace FlotaVehicular.ApiChecks;

internal static class SqlCategoryChecks
{
    public static async Task RunAsync()
    {
        // Base aislada, creada y eliminada exclusivamente por esta ejecución.
        string database = "FlotaCategorias_Check_" + Guid.NewGuid().ToString("N");
        string connection = $"Server=(localdb)\\MSSQLLocalDB;Database={database};Integrated Security=true;TrustServerCertificate=true";
        var sql = new List<string>();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection).LogTo(sql.Add).Options;
        await using var setup = new AppDbContext(options);
        int checks = 0;
        void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("FAIL SQL: " + message);
            checks++;
            Console.WriteLine("PASS SQL: " + message);
        }

        async Task<T> Request<T>(Func<ICategoriaActivoService, Task<T>> action)
        {
            await using var context = new AppDbContext(options);
            return await action(new CategoriaActivoService(new CategoriaActivoRepository(context)));
        }

        try
        {
            var migrator = setup.GetService<IMigrator>();
            await migrator.MigrateAsync();
            Check((await setup.Database.GetAppliedMigrationsAsync()).Count() == setup.Database.GetMigrations().Count(),
                "Migración inicial aplicada por completo");

            var created = await Request(s => s.AddAsync(new CategoriaActivoCreateDto
            {
                Nombre = "  Camiones nuevos  ", IntervaloKm = 15000, IntervaloDias = 120
            }));
            Check(created.IdCategoria > 0, "SQL genera ID para la categoría");

            // Vehículo persistido directamente en SQL Server para validar el conteo y la relación.
            await setup.Database.ExecuteSqlRawAsync("""
                INSERT INTO Vehiculo (IdCategoria, Codigo, Nombre, Placa, Marca, Modelo, Anio,
                    KilometrajeActual, UltimoKilometrajeMantenimiento, Criticidad, Estado,
                    FechaAdquisicion, ValorReferencia, Activo)
                VALUES ({0}, 'BUS-070', 'Mercedes-Benz Sprinter (BUS070)', 'BUS070', 'Mercedes-Benz', 'Sprinter', 2024,
                    0, 0, 'Alta', 'Operativo', '20240101', 0, 1);
                """, created.IdCategoria);

            var detail = await Request(s => s.GetByIdAsync(created.IdCategoria));
            Check(detail.CantidadVehiculos == 1 && detail.Vehiculos.Single().Codigo == "BUS-070" &&
                detail.Vehiculos.Single().Nombre == "Mercedes-Benz Sprinter (BUS070)",
                "Detalle con conteo y relación persistida");
            var list = await Request(s => s.GetAllAsync());
            Check(list.Single(c => c.IdCategoria == created.IdCategoria).CantidadVehiculos == 1,
                "Listado con conteos incluyendo categorías con vehículos");
            Check(sql.Any(command => command.Contains("COUNT(*)")), "Conteo ejecutado en SQL Server");

            await Request(s => s.UpdateAsync(created.IdCategoria, new CategoriaActivoUpdateDto
            {
                Nombre = "Buses actualizados", IntervaloKm = 12000, IntervaloDias = 100
            }));
            detail = await Request(s => s.GetByIdAsync(created.IdCategoria));
            Check(detail.Nombre == "Buses actualizados" && detail.IntervaloKm == 12000 && detail.Vehiculos.Count == 1,
                "Actualización persistida sin alterar los vehículos");

            bool blocked = false;
            try { await Request(async s => { await s.DeleteAsync(created.IdCategoria); return true; }); }
            catch (ConflictException) { blocked = true; }
            Check(blocked && await setup.CategoriaActivo.AnyAsync(c => c.IdCategoria == created.IdCategoria),
                "Eliminación bloqueada conserva categoría relacionada");

            blocked = false;
            try
            {
                await Request(s => s.AddAsync(new CategoriaActivoCreateDto
                {
                    Nombre = "BUSES ACTUALIZADOS", IntervaloKm = 100, IntervaloDias = 10
                }));
            }
            catch (ConflictException) { blocked = true; }
            Check(blocked, "Unicidad comprobada contra SQL Server");

            var sinVehiculos = await Request(s => s.AddAsync(new CategoriaActivoCreateDto
            {
                Nombre = "Categoría sin vehículos", IntervaloKm = 5000, IntervaloDias = 30
            }));
            await Request(async s => { await s.DeleteAsync(sinVehiculos.IdCategoria); return true; });
            Check(!await setup.CategoriaActivo.AnyAsync(c => c.IdCategoria == sinVehiculos.IdCategoria),
                "Eliminación sin relaciones persistida");

            await migrator.MigrateAsync("0");
            Check((await setup.Database.GetAppliedMigrationsAsync()).Count() == 0,
                "Reversión total desaplica la migración");
            await setup.Database.MigrateAsync();
            Check(!setup.Database.HasPendingModelChanges(), "Modelo y migraciones sincronizados");
            Console.WriteLine($"OK: {checks} comprobaciones con SQL Server LocalDB.");
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
            Console.WriteLine("Base temporal eliminada: " + database);
        }
    }
}
