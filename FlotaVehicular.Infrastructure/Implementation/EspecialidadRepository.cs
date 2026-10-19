using FlotaVehicular.Domain.Entities;

using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class EspecialidadRepository : IEspecialidadRepository
{
    private readonly AppDbContext _context;

    public EspecialidadRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Especialidad>> GetAllAsync()
    {
        return _context.Especialidad
            .AsNoTracking()
            .Include(e => e.TecnicoEspecialidades)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
    }

    public Task<Especialidad?> GetByIdAsync(int id)
    {
        return _context.Especialidad
            .AsNoTracking()
            .Include(e => e.TecnicoEspecialidades)
                .ThenInclude(te => te.Tecnico)
            .FirstOrDefaultAsync(e => e.IdEspecialidad == id);
    }

    public async Task<Especialidad> AddAsync(
        Especialidad especialidad)
    {
        _context.Especialidad.Add(especialidad);
        await _context.SaveChangesAsync();

        return especialidad;
    }

    public async Task<bool> UpdateAsync(
        Especialidad especialidad)
    {
        _context.Entry(especialidad).State = EntityState.Modified;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var especialidad =
            await _context.Especialidad.FindAsync(id);

        if (especialidad is null)
            return false;

        _context.Especialidad.Remove(especialidad);

        return await _context.SaveChangesAsync() > 0;
    }

    public Task<bool> ExisteNombreAsync(
        string nombre, int? excluirId = null)
    {
        string nombreNormalizado =
            nombre.Trim().ToUpperInvariant();

        return _context.Especialidad.AnyAsync(e =>
            e.Nombre.ToUpper() == nombreNormalizado &&
            (!excluirId.HasValue ||
             e.IdEspecialidad != excluirId.Value));
    }

    public Task<bool> TieneTecnicosAsync(int idEspecialidad)
    {
        return _context.TecnicoEspecialidad.AnyAsync(
            te => te.IdEspecialidad == idEspecialidad);
    }
}
