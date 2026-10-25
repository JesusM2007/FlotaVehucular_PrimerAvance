using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Implementation;

public class OrdenMantenimientoRepository
    : IOrdenMantenimientoRepository
{
    private readonly AppDbContext _context;

    public OrdenMantenimientoRepository(AppDbContext context)
    {
        _context = context;
    }


    public Task<List<OrdenMantenimiento>> GetAllAsync(int? idVehiculo = null)
    {
        return _context.OrdenMantenimiento
            .AsNoTracking()
            .Include(o => o.Vehiculo)
                .ThenInclude(v => v.Categoria)
            .Where(o => !idVehiculo.HasValue || o.IdVehiculo == idVehiculo.Value)
            .OrderByDescending(o => o.FechaSolicitud)
            .ToListAsync();
    }


    public Task<OrdenMantenimiento?> GetByIdAsync(int id)
    {
        return _context.OrdenMantenimiento
            .AsNoTracking()
            .Include(o => o.Vehiculo)
                .ThenInclude(v => v.Categoria)
            .FirstOrDefaultAsync(o => o.IdOrden == id);
    }

    public Task<Vehiculo?> GetVehiculoAsync(int idVehiculo)
    {
        return _context.Vehiculo
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);
    }

    public async Task<OrdenMantenimiento> AddAsync(
        OrdenMantenimiento orden)
    {
        var ultimoId = await _context.OrdenMantenimiento
            .MaxAsync(o => (int?)o.IdOrden) ?? 0;

        orden.IdOrden = ultimoId + 1;

        orden.NumeroOrden = $"OM-{orden.IdOrden:000000}";

        _context.OrdenMantenimiento.Add(orden);

        await _context.SaveChangesAsync();

        return orden;
    }
}
