using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class TecnicoRepository(AppDbContext context) : ITecnicoRepository
{
    public Task<List<TecnicoConsulta>> GetAllAsync(bool? disponibilidad, int? idEspecialidad) =>
        context.Tecnico.AsNoTracking()
            .Where(t => (!disponibilidad.HasValue || t.Disponibilidad == disponibilidad)
                && (!idEspecialidad.HasValue || t.TecnicoEspecialidades.Any(te => te.IdEspecialidad == idEspecialidad)))
            .OrderBy(t => t.NombreCompleto)
            .Select(t => new TecnicoConsulta
            {
                Tecnico = t,
                CantidadEspecialidades = t.TecnicoEspecialidades.Count()
            }).ToListAsync();

    public Task<TecnicoConsulta?> GetByIdAsync(int id) =>
        context.Tecnico.AsNoTracking()
            .Where(t => t.IdTecnico == id)
            .Include(t => t.TecnicoEspecialidades).ThenInclude(te => te.Especialidad)
            .Select(t => new TecnicoConsulta
            {
                Tecnico = t,
                CantidadEspecialidades = t.TecnicoEspecialidades.Count()
            }).FirstOrDefaultAsync();

    public async Task<Tecnico> AddAsync(Tecnico tecnico)
    {
        context.Tecnico.Add(tecnico);
        await context.SaveChangesAsync();
        return tecnico;
    }

    public async Task<bool> UpdateAsync(Tecnico tecnico)
    {
        // Marca solo el técnico; no actualiza el grafo de especialidades del detalle.
        context.Entry(tecnico).State = EntityState.Modified;
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tecnico = await context.Tecnico.FindAsync(id);
        if (tecnico is null)
            return false;

        context.Tecnico.Remove(tecnico);
        return await context.SaveChangesAsync() > 0;
    }

    public Task<bool> ExisteIdentificacionAsync(string identificacion, int? excluirId = null)
    {
        string normalizada = identificacion.Trim().ToUpperInvariant();
        return context.Tecnico.AnyAsync(t => t.Identificacion.ToUpper() == normalizada
            && (!excluirId.HasValue || t.IdTecnico != excluirId.Value));
    }

    public Task<bool> EspecialidadExisteAsync(int idEspecialidad) =>
        context.Especialidad.AnyAsync(e => e.IdEspecialidad == idEspecialidad);

    public Task<bool> TieneEspecialidadAsync(int idTecnico, int idEspecialidad) =>
        context.TecnicoEspecialidad.AnyAsync(te => te.IdTecnico == idTecnico && te.IdEspecialidad == idEspecialidad);

    public async Task AsociarEspecialidadAsync(int idTecnico, int idEspecialidad, string nivelCertificacion, DateTime fechaDesde)
    {
        context.TecnicoEspecialidad.Add(new TecnicoEspecialidad
        {
            IdTecnico = idTecnico,
            IdEspecialidad = idEspecialidad,
            NivelCertificacion = nivelCertificacion,
            FechaDesde = fechaDesde
        });
        await context.SaveChangesAsync();
    }

    public async Task<bool> DesasociarEspecialidadAsync(int idTecnico, int idEspecialidad) =>
        await context.TecnicoEspecialidad
            .Where(te => te.IdTecnico == idTecnico && te.IdEspecialidad == idEspecialidad)
            .ExecuteDeleteAsync() == 1;

    public Task<bool> TieneEspecialidadesAsync(int idTecnico) =>
        context.TecnicoEspecialidad.AnyAsync(te => te.IdTecnico == idTecnico);

    public Task<bool> TieneAsignacionesAsync(int idTecnico) =>
        context.AsignacionTecnico.AnyAsync(a => a.IdTecnico == idTecnico);
}
