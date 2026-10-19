using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;

namespace FlotaVehicular.Application.Interfaces;

public interface IEspecialidadService
{
    Task<Result<IEnumerable<EspecialidadListDto>>> GetAllAsync();
    Task<Result<EspecialidadDetailDto>> GetByIdAsync(int id);
    Task<Result<EspecialidadDetailDto>> AddAsync(EspecialidadCreateDto dto);
    Task<Result<EspecialidadDetailDto>> UpdateAsync(int id, EspecialidadUpdateDto dto);
    Task<Result<int>> DeleteAsync(int id);
}
