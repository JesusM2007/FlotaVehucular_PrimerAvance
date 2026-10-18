using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;

namespace FlotaVehicular.Infrastructure.Interfaces;

public interface IEspecialidadRepository
{
    Task<List<EspecialidadConsulta>> GetAllAsync();
    Task<EspecialidadConsulta?> GetByIdAsync(int id);
    Task<Especialidad> AddAsync(Especialidad especialidad);
    Task<bool> UpdateAsync(Especialidad especialidad);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
    Task<bool> TieneTecnicosAsync(int idEspecialidad);
}
