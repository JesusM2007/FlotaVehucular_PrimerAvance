using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Implementation;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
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
            await migrator.MigrateAsync("20260927162900_InitialCreate");
            setup.CategoriaActivo.Add(new CategoriaActivo
            {
                IdCategoria = 40, Nombre = "Buses existentes", IntervaloKm = 10000, IntervaloDias = 90
            });
            await setup.SaveChangesAsync();
            // Datos de la versión anterior: aún no existen Nombre ni RowVersion.
            await setup.Database.ExecuteSqlRawAsync("""
                INSERT INTO Vehiculo (IdVehiculo, IdCategoria, Codigo, Placa, Marca, Modelo, Anio,
                    KilometrajeActual, UltimoKilometrajeMantenimiento, Criticidad, Estado,
                    FechaAdquisicion, ValorReferencia, Activo)
                VALUES (70, 40, 'BUS-070', 'BUS070', 'Mercedes-Benz', 'Sprinter', 2024,
                    0, 0, 'Alta', 'Operativo', '20240101', 0, 1);
                """);
            setup.ChangeTracker.Clear();
            await setup.Database.MigrateAsync();
            Check((await setup.Database.GetAppliedMigrationsAsync()).Count() == setup.Database.GetMigrations().Count(),
                "Migración incremental aplicada sobre datos existentes");

            var created = await Request(s => s.AddAsync(new CategoriaActivoCreateDto
            {
                Nombre = "  Camiones nuevos  ", IntervaloKm = 15000, IntervaloDias = 120
            }));
            Check(created.IdCategoria > 40, "SQL genera ID posterior al máximo existente");
            var detail = await Request(s => s.GetByIdAsync(40));
            Check(detail.CantidadVehiculos == 1 && detail.Vehiculos.Single().Codigo == "BUS-070",
                "Detalle con conteo y relación persistida");
            var list = await Request(s => s.GetAllAsync());
            Check(list.Single(c => c.IdCategoria == 40).CantidadVehiculos == 1 &&
                list.Single(c => c.IdCategoria == created.IdCategoria).CantidadVehiculos == 0,
                "Listado con conteos incluyendo cero");
            Check(sql.Any(command => command.Contains("COUNT(*)")), "Conteo ejecutado en SQL Server");

            await Request(s => s.UpdateAsync(40, new CategoriaActivoUpdateDto
            {
                Nombre = "Buses actualizados", IntervaloKm = 12000, IntervaloDias = 100
            }));
            detail = await Request(s => s.GetByIdAsync(40));
            Check(detail.Nombre == "Buses actualizados" && detail.IntervaloKm == 12000 && detail.Vehiculos.Count == 1,
                "Actualización persistida sin alterar los vehículos");

            bool blocked = false;
            try { await Request(async s => { await s.DeleteAsync(40); return true; }); }
            catch (ConflictException) { blocked = true; }
            Check(blocked && await setup.CategoriaActivo.AnyAsync(c => c.IdCategoria == 40),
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
            await Request(async s => { await s.DeleteAsync(created.IdCategoria); return true; });
            Check(!await setup.CategoriaActivo.AnyAsync(c => c.IdCategoria == created.IdCategoria),
                "Eliminación sin relaciones persistida");

            await migrator.MigrateAsync("20260927162900_InitialCreate");
            Check(await setup.CategoriaActivo.AnyAsync(c => c.IdCategoria == 40),
                "Reversión de migración conserva datos");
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
