using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;

namespace FlotaVehicular.Infrastructure.Interfaces;

public interface ITecnicoRepository
{
    Task<List<TecnicoConsulta>> GetAllAsync(bool? disponibilidad, int? idEspecialidad);
    Task<TecnicoConsulta?> GetByIdAsync(int id);
    Task<Tecnico> AddAsync(Tecnico tecnico);
    Task<bool> UpdateAsync(Tecnico tecnico);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteIdentificacionAsync(string identificacion, int? excluirId = null);
    Task<bool> EspecialidadExisteAsync(int idEspecialidad);
    Task<bool> TieneEspecialidadAsync(int idTecnico, int idEspecialidad);
    Task AsociarEspecialidadAsync(int idTecnico, int idEspecialidad, string nivelCertificacion, DateTime fechaDesde);
    Task<bool> DesasociarEspecialidadAsync(int idTecnico, int idEspecialidad);
    Task<bool> TieneEspecialidadesAsync(int idTecnico);
    Task<bool> TieneAsignacionesAsync(int idTecnico);
}
