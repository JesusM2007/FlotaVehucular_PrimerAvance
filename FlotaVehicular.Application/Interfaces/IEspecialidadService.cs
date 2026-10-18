using FlotaVehicular.Application.DTO;

namespace FlotaVehicular.Application.Interfaces;

public interface IEspecialidadService
{
    Task<List<EspecialidadListDto>> GetAllAsync();
    Task<EspecialidadDetailDto> GetByIdAsync(int id);
    Task<EspecialidadDetailDto> AddAsync(EspecialidadCreateDto dto);
    Task<EspecialidadDetailDto> UpdateAsync(int id, EspecialidadUpdateDto dto);
    Task DeleteAsync(int id);
}
