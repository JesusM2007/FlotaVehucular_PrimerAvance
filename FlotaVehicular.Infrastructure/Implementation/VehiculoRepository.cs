using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly AppDbContext _context;
    public VehiculoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vehiculo?> AddAsync(Vehiculo vehiculo)
    {
        _context.Vehiculo.Add(vehiculo);
        await _context.SaveChangesAsync();
        return vehiculo;
    }

    public void Delete(int id)
    {
        _context.Vehiculo.Where(v => v.IdVehiculo == id).ExecuteDelete();
    }

    public async Task<IEnumerable<Vehiculo>> GetAllAsync()
    {
        return await _context.Vehiculo.ToListAsync();
    }

    public async Task<Vehiculo?> GetByIdAsync(int id)
    {
        return await _context.Vehiculo.AsNoTracking().FirstOrDefaultAsync(v => v.IdVehiculo == id);
    }

    public void Update(Vehiculo vehiculo)
    {
        _context.Vehiculo.Update(vehiculo);
        _context.SaveChanges();
    }
}
