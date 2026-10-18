
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class CategoriaActivoRepository : ICategoriaActivoRepository
{
    private readonly AppDbContext _context;

    public CategoriaActivoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<CategoriaActivoConsulta>> GetAllAsync()
    {
        return _context.CategoriaActivo
            .AsNoTracking()
            .OrderBy(c => c.IdCategoria)
            .Select(c => new CategoriaActivoConsulta
            {
                Categoria = c,
                CantidadVehiculos = c.Vehiculos.Count()
            })
            .ToListAsync();
    }

    public Task<CategoriaActivoConsulta?> GetByIdAsync(int id)
    {
        return _context.CategoriaActivo
            .AsNoTracking()
            .Where(c => c.IdCategoria == id)
            .Include(c => c.Vehiculos)
            .Select(c => new CategoriaActivoConsulta
            {
                Categoria = c,
                CantidadVehiculos = c.Vehiculos.Count()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CategoriaActivo> AddAsync(
        CategoriaActivo categoria)
    {
        _context.CategoriaActivo.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task<bool> UpdateAsync(
        CategoriaActivo categoria)
    {
        // Marca solo la categoría; no actualiza el grafo de vehículos del detalle.
        _context.Entry(categoria).State = EntityState.Modified;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var categoria = await _context.CategoriaActivo.FindAsync(id);

        if (categoria is null)
            return false;

        _context.CategoriaActivo.Remove(categoria);

        return await _context.SaveChangesAsync() > 0;
    }
    public Task<bool> ExisteNombreAsync(
        string nombre, int? excluirId = null)
    {
        string nombreNormalizado = nombre.Trim().ToUpperInvariant();

        return _context.CategoriaActivo.AnyAsync(c =>
            c.Nombre.ToUpper() == nombreNormalizado &&
            (!excluirId.HasValue ||
             c.IdCategoria != excluirId.Value));
    }
    public Task<bool> TieneVehiculosAsync(int idCategoria)
    {
        return _context.Vehiculo.AnyAsync(
            v => v.IdCategoria == idCategoria);
    }
}
