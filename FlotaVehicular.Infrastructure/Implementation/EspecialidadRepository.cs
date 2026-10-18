using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class EspecialidadRepository(AppDbContext context) : IEspecialidadRepository
{
    public Task<List<EspecialidadConsulta>> GetAllAsync() =>
        context.Especialidad.AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Select(e => new EspecialidadConsulta
            {
                Especialidad = e,
                CantidadTecnicos = e.TecnicoEspecialidades.Count()
            }).ToListAsync();

    public Task<EspecialidadConsulta?> GetByIdAsync(int id) =>
        context.Especialidad.AsNoTracking()
            .Where(e => e.IdEspecialidad == id)
            .Include(e => e.TecnicoEspecialidades).ThenInclude(te => te.Tecnico)
            .Select(e => new EspecialidadConsulta
            {
                Especialidad = e,
                CantidadTecnicos = e.TecnicoEspecialidades.Count()
            }).FirstOrDefaultAsync();

    public async Task<Especialidad> AddAsync(Especialidad especialidad)
    {
        context.Especialidad.Add(especialidad);
        await context.SaveChangesAsync();
        return especialidad;
    }

    public async Task<bool> UpdateAsync(Especialidad especialidad)
    {
        // Marca solo la especialidad; no actualiza el grafo de técnicos del detalle.
        context.Entry(especialidad).State = EntityState.Modified;
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var especialidad = await context.Especialidad.FindAsync(id);
        if (especialidad is null)
            return false;

        context.Especialidad.Remove(especialidad);
        return await context.SaveChangesAsync() > 0;
    }

    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
    {
        string normalizado = nombre.Trim().ToUpperInvariant();
        return context.Especialidad.AnyAsync(e => e.Nombre.ToUpper() == normalizado
            && (!excluirId.HasValue || e.IdEspecialidad != excluirId.Value));
    }

    public Task<bool> TieneTecnicosAsync(int idEspecialidad) =>
        context.TecnicoEspecialidad.AnyAsync(te => te.IdEspecialidad == idEspecialidad);
}
