using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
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

    public Task<List<Vehiculo>> GetAllAsync(
        int? idCategoria, string? estado)
    {
        return _context.Vehiculo
            .AsNoTracking()
            .Include(v => v.Categoria)
            .Include(v => v.Ordenes)
            .Where(v =>
                (!idCategoria.HasValue ||
                 v.IdCategoria == idCategoria.Value) &&
                (estado == null || v.Estado == estado))
            .OrderBy(v => v.Codigo)
            .ToListAsync();
    }

    public Task<Vehiculo?> GetByIdAsync(int id)
    {
        return _context.Vehiculo
            .AsNoTracking()
            .Include(v => v.Categoria)
            .Include(v => v.Ordenes)
            .FirstOrDefaultAsync(v => v.IdVehiculo == id);
    }

    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo)
    {
        _context.Vehiculo.Add(vehiculo);
        await _context.SaveChangesAsync();

        return vehiculo;
    }

    public async Task UpdateAsync(Vehiculo vehiculo)
    {
        _context.Entry(vehiculo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public Task<bool> CategoriaExisteAsync(int id)
    {
        return _context.CategoriaActivo.AnyAsync(
            c => c.IdCategoria == id);
    }

    public Task<bool> CodigoExisteAsync(
        string codigo, int? excluirId = null)
    {
        return _context.Vehiculo.AnyAsync(v =>
            v.Codigo.ToUpper() == codigo &&
            (!excluirId.HasValue ||
             v.IdVehiculo != excluirId.Value));
    }

    public Task<bool> PlacaExisteAsync(
        string placa, int? excluirId = null)
    {
        return _context.Vehiculo.AnyAsync(v =>
            v.Placa.ToUpper() == placa &&
            (!excluirId.HasValue ||
             v.IdVehiculo != excluirId.Value));
    }

    public async Task<bool> TryDeactivateAsync(
        int id, byte[] version)
    {
        var resultado = await _context.Vehiculo
            .Where(v =>
                v.IdVehiculo == id &&
                v.RowVersion == version &&
                v.Activo &&
                !v.Ordenes.Any(o =>
                    o.EstadoActual != "Completada" &&
                    o.EstadoActual != "Cancelada" &&
                    o.EstadoActual != "Rechazada"))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(v => v.Activo, false)
                .SetProperty(v => v.Estado, "Dado de Baja"));

        return resultado == 1;
    }

    public async Task<bool> TryChangeStateAsync(
        int id, byte[] version, string estado)
    {
        var resultado = await _context.Vehiculo
            .Where(v =>
                v.IdVehiculo == id &&
                v.RowVersion == version &&
                v.Activo &&
                !v.Ordenes.Any(o =>
                    o.EstadoActual != "Completada" &&
                    o.EstadoActual != "Cancelada" &&
                    o.EstadoActual != "Rechazada"))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(v => v.Estado, estado)
                .SetProperty(v => v.Activo,
                    estado != "Dado de Baja"));

        return resultado == 1;
    }
}