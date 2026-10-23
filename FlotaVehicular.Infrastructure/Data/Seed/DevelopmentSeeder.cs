using FlotaVehicular.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Data.Seed;

public static class DevelopmentSeeder
{
    // Version sincronica para Update-Database
    public static void Seed(DbContext context) =>
        SeedAsync(context, CancellationToken.None)
            .GetAwaiter().GetResult();

    public static async Task SeedAsync(
        DbContext context,
        CancellationToken ct)
    {
        var db = (AppDbContext)context;

        // Guardar todos los cambios en una transaccion
        await using var transaction =
            db.Database.CurrentTransaction is null
                ? await db.Database.BeginTransactionAsync(ct)
                : null;

        // 1. CATEGORIAS
        var categorias = DemoData.Categorias();

        var nombresCategoria = (await db.CategoriaActivo
            .Select(c => c.Nombre).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var categoria in categorias)
        {
            if (nombresCategoria.Add(categoria.Nombre))
                db.CategoriaActivo.Add(categoria);
        }

        // 2. ESPECIALIDADES
        var especialidades = DemoData.Especialidades();

        var nombresEspecialidad = (await db.Especialidad
            .Select(e => e.Nombre).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var especialidad in especialidades)
        {
            if (nombresEspecialidad.Add(especialidad.Nombre))
                db.Especialidad.Add(especialidad);
        }

        await db.SaveChangesAsync(ct);

        // 3. TECNICOS
        var tecnicos = DemoData.Tecnicos();

        var identificaciones = (await db.Tecnico
            .Select(t => t.Identificacion).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var tecnico in tecnicos)
        {
            if (identificaciones.Add(tecnico.Identificacion))
                db.Tecnico.Add(tecnico);
        }

        // 4. PROVEEDORES
        var proveedores = DemoData.Proveedores();

        var nombresProveedor = (await db.Proveedor
            .Select(p => p.Nombre).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var siguienteProveedor = (await db.Proveedor
            .MaxAsync(p => (int?)p.IdProveedor, ct) ?? 0) + 1;

        foreach (var proveedor in proveedores)
        {
            if (nombresProveedor.Add(proveedor.Nombre))
            {
                proveedor.IdProveedor = siguienteProveedor++;
                db.Proveedor.Add(proveedor);
            }
        }

        // 5. REPUESTOS
        var repuestos = DemoData.Repuestos();

        var codigosRepuesto = (await db.Repuesto
            .Select(r => r.Codigo).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var siguienteRepuesto = (await db.Repuesto
            .MaxAsync(r => (int?)r.IdRepuesto, ct) ?? 0) + 1;

        foreach (var repuesto in repuestos)
        {
            if (codigosRepuesto.Add(repuesto.Codigo))
            {
                repuesto.IdRepuesto = siguienteRepuesto++;
                db.Repuesto.Add(repuesto);
            }
        }

        await db.SaveChangesAsync(ct);

        // 6. VEHICULOS
        // Obtener los IDs reales de las categorias
        var listaCategorias = categorias
            .Select(c => c.Nombre).ToArray();

        var idsCategoria = await db.CategoriaActivo
            .Where(c => listaCategorias.Contains(c.Nombre))
            .ToDictionaryAsync(
                c => c.Nombre,
                c => c.IdCategoria,
                ct);

        var vehiculos = DemoData.Vehiculos(idsCategoria);

        var codigosVehiculo = (await db.Vehiculo
            .Select(v => v.Codigo).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var vehiculo in vehiculos)
        {
            if (codigosVehiculo.Add(vehiculo.Codigo))
                db.Vehiculo.Add(vehiculo);
        }

        await db.SaveChangesAsync(ct);

        // 7. RELACION TECNICO - ESPECIALIDAD
        var identificacionesSeed = tecnicos
            .Select(t => t.Identificacion)
            .ToArray();

        var idsTecnicos = await db.Tecnico
            .Where(t => identificacionesSeed.Contains(t.Identificacion))
            .ToDictionaryAsync(
                t => t.Identificacion,
                t => t.IdTecnico,
                ct);

        var listaEspecialidades = especialidades
            .Select(e => e.Nombre).ToArray();

        var idsEspecialidad = await db.Especialidad
            .Where(e => listaEspecialidades.Contains(e.Nombre))
            .ToDictionaryAsync(
                e => e.Nombre,
                e => e.IdEspecialidad,
                ct);

        var asociacionesTecnico =
            (await db.TecnicoEspecialidad
                .Select(a => new
                {
                    a.IdTecnico,
                    a.IdEspecialidad
                })
                .ToListAsync(ct))
            .Select(a => (a.IdTecnico, a.IdEspecialidad))
            .ToHashSet();

        for (int i = 0; i < tecnicos.Count; i++)
        {
            int idTecnico =
                idsTecnicos[tecnicos[i].Identificacion];

            for (int j = 0; j < 2; j++)
            {
                int idEspecialidad = idsEspecialidad[
                    especialidades[
                        (i + j) % especialidades.Count
                    ].Nombre];

                if (asociacionesTecnico.Add(
                    (idTecnico, idEspecialidad)))
                {
                    db.TecnicoEspecialidad.Add(
                        new TecnicoEspecialidad
                        {
                            IdTecnico = idTecnico,
                            IdEspecialidad = idEspecialidad,
                            NivelCertificacion = j == 0
                                ? "Intermedio"
                                : "Avanzado",
                            FechaDesde = new DateTime(2024, 2, 1)
                        });
                }
            }
        }

        // 8. RELACION REPUESTO - PROVEEDOR
        var codigosSeed = repuestos
            .Select(r => r.Codigo).ToArray();

        var idsRepuesto = await db.Repuesto
            .Where(r => codigosSeed.Contains(r.Codigo) && r.Activo)
            .ToDictionaryAsync(
                r => r.Codigo,
                r => r.IdRepuesto,
                ct);

        var proveedoresSeed = proveedores
            .Select(p => p.Nombre).ToArray();

        var idsProveedor = await db.Proveedor
            .Where(p => proveedoresSeed.Contains(p.Nombre))
            .ToDictionaryAsync(
                p => p.Nombre,
                p => p.IdProveedor,
                ct);

        var asociacionesProveedor =
            (await db.RepuestoProveedor
                .Select(a => new
                {
                    a.IdRepuesto,
                    a.IdProveedor
                })
                .ToListAsync(ct))
            .Select(a => (a.IdRepuesto, a.IdProveedor))
            .ToHashSet();

        decimal[] preciosBase =
        [
            4500m, 7500m, 22500m, 6000m, 65000m,
            28000m, 48000m, 3500m, 32000m, 5000m
        ];
        for (int i = 0; i < repuestos.Count; i++)
        {
            if (!idsRepuesto.TryGetValue(repuestos[i].Codigo, out int idRepuesto))
                continue;

            for (int j = 0; j < 2; j++)
            {
                int idProveedor = idsProveedor[
                    proveedores[
                        (i + j) % proveedores.Count
                    ].Nombre];

                if (asociacionesProveedor.Add(
                    (idRepuesto, idProveedor)))
                {
                    db.RepuestoProveedor.Add(
                        new RepuestoProveedor
                        {
                            IdRepuesto = idRepuesto,
                            IdProveedor = idProveedor,
                            PrecioOfrecido = j == 0
                                ? preciosBase[i]
                                : preciosBase[i] * 1.08m,

                            TiempoEntregaDias = j == 0 ? 5 : 2
                        });
                }
            }
        }

        // 9. ORDENES DE MANTENIMIENTO BASICAS
        var codigosVehiculosSeed = vehiculos
            .Select(v => v.Codigo).ToArray();

        var idsVehiculo = await db.Vehiculo
            .Where(v => codigosVehiculosSeed.Contains(v.Codigo))
            .ToDictionaryAsync(
                v => v.Codigo,
                v => v.IdVehiculo,
                ct);

        var ordenes = DemoData.Ordenes(idsVehiculo);

        var numerosOrden = (await db.OrdenMantenimiento
            .Select(o => o.NumeroOrden).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var siguienteOrden = (await db.OrdenMantenimiento
            .MaxAsync(o => (int?)o.IdOrden, ct) ?? 0) + 1;

        foreach (var orden in ordenes)
        {
            if (numerosOrden.Add(orden.NumeroOrden))
            {
                orden.IdOrden = siguienteOrden++;
                db.OrdenMantenimiento.Add(orden);
            }
        }

        await db.SaveChangesAsync(ct);

        if (transaction is not null)
            await transaction.CommitAsync(ct);
    }
}