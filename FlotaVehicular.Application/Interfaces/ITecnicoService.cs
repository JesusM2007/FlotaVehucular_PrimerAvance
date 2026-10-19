using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;

namespace FlotaVehicular.Application.Interfaces;

public interface ITecnicoService
{
    Task<Result<IEnumerable<TecnicoListDto>>> GetAllAsync(TecnicoFiltroDto filtro);
    Task<Result<TecnicoDetailDto>> GetByIdAsync(int id);
    Task<Result<TecnicoDetailDto>> AddAsync(TecnicoCreateDto dto);
    Task<Result<TecnicoDetailDto>> UpdateAsync(int id, TecnicoUpdateDto dto);
    Task<Result<int>> DeleteAsync(int id);
    Task<Result<TecnicoDetailDto>> AsociarEspecialidadAsync(int id, AsignarEspecialidadDto dto);
    Task<Result<TecnicoDetailDto>> DesasociarEspecialidadAsync(int id, int idEspecialidad);
}
