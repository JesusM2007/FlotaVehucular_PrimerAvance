using FlotaVehicular.Application.DTO;

namespace FlotaVehicular.Application.Interfaces;

public interface ITecnicoService
{
    Task<List<TecnicoListDto>> GetAllAsync(TecnicoFiltroDto filtro);
    Task<TecnicoDetailDto> GetByIdAsync(int id);
    Task<TecnicoDetailDto> AddAsync(TecnicoCreateDto dto);
    Task<TecnicoDetailDto> UpdateAsync(int id, TecnicoUpdateDto dto);
    Task DeleteAsync(int id);
    Task<TecnicoDetailDto> AsociarEspecialidadAsync(int id, AsignarEspecialidadDto dto);
    Task<TecnicoDetailDto> DesasociarEspecialidadAsync(int id, int idEspecialidad);
}
