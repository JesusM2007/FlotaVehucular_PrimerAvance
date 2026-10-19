using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Implementation;

public class TecnicoRepository : ITecnicoRepository
{
    private readonly AppDbContext _context;

    public TecnicoRepository(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public Task<List<Tecnico>> GetAllAsync(
        bool? disponibilidad, int? idEspecialidad)
    {
        return _context.Tecnico
            .AsNoTracking()
            .Include(t => t.TecnicoEspecialidades)
            .Where(t =>
                (!disponibilidad.HasValue ||
                 t.Disponibilidad == disponibilidad.Value) &&
                (!idEspecialidad.HasValue ||
                 t.TecnicoEspecialidades.Any(te =>
                     te.IdEspecialidad == idEspecialidad.Value)))
            .OrderBy(t => t.NombreCompleto)
            .ToListAsync();
    }

    // GET BY ID
    public Task<Tecnico?> GetByIdAsync(int id)
    {
        return _context.Tecnico
            .AsNoTracking()
            .Include(t => t.TecnicoEspecialidades)
                .ThenInclude(te => te.Especialidad)
            .FirstOrDefaultAsync(t => t.IdTecnico == id);
    }

    // CREATE
    public async Task<Tecnico> AddAsync(Tecnico tecnico)
    {
        _context.Tecnico.Add(tecnico);
        await _context.SaveChangesAsync();

        return tecnico;
    }

    // UPDATE
    public async Task<bool> UpdateAsync(Tecnico tecnico)
    {
        _context.Entry(tecnico).State = EntityState.Modified;

        return await _context.SaveChangesAsync() > 0;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var tecnico = await _context.Tecnico.FindAsync(id);

        if (tecnico is null)
            return false;

        _context.Tecnico.Remove(tecnico);

        return await _context.SaveChangesAsync() > 0;
    }

    // VALIDAR IDENTIFICACION
    public Task<bool> ExisteIdentificacionAsync(
        string identificacion, int? excluirId = null)
    {
        string normalizada =
            identificacion.Trim().ToUpperInvariant();

        return _context.Tecnico.AnyAsync(t =>
            t.Identificacion.ToUpper() == normalizada &&
            (!excluirId.HasValue ||
             t.IdTecnico != excluirId.Value));
    }

    // VALIDAR ESPECIALIDAD
    public Task<bool> EspecialidadExisteAsync(int idEspecialidad)
    {
        return _context.Especialidad.AnyAsync(e =>
            e.IdEspecialidad == idEspecialidad);
    }

    // VERIFICAR ASOCIACION
    public Task<bool> TieneEspecialidadAsync(
        int idTecnico, int idEspecialidad)
    {
        return _context.TecnicoEspecialidad.AnyAsync(te =>
            te.IdTecnico == idTecnico &&
            te.IdEspecialidad == idEspecialidad);
    }

    // ASOCIAR ESPECIALIDAD
    public async Task AsociarEspecialidadAsync(
        int idTecnico,
        int idEspecialidad,
        string nivelCertificacion,
        DateTime fechaDesde)
    {
        var relacion = new TecnicoEspecialidad
        {
            IdTecnico = idTecnico,
            IdEspecialidad = idEspecialidad,
            NivelCertificacion = nivelCertificacion,
            FechaDesde = fechaDesde
        };

        _context.TecnicoEspecialidad.Add(relacion);

        await _context.SaveChangesAsync();
    }

    // DESASOCIAR ESPECIALIDAD
    public async Task<bool> DesasociarEspecialidadAsync(
        int idTecnico, int idEspecialidad)
    {
        var relacion = await _context.TecnicoEspecialidad
            .FirstOrDefaultAsync(te =>
                te.IdTecnico == idTecnico &&
                te.IdEspecialidad == idEspecialidad);

        if (relacion is null)
            return false;

        _context.TecnicoEspecialidad.Remove(relacion);

        return await _context.SaveChangesAsync() > 0;
    }

    // VERIFICAR ESPECIALIDADES
    public Task<bool> TieneEspecialidadesAsync(int idTecnico)
    {
        return _context.TecnicoEspecialidad.AnyAsync(te =>
            te.IdTecnico == idTecnico);
    }

    // VERIFICAR ORDENES ASIGNADAS
    public Task<bool> TieneAsignacionesAsync(int idTecnico)
    {
        return _context.AsignacionTecnico.AnyAsync(a =>
            a.IdTecnico == idTecnico);
    }
}
