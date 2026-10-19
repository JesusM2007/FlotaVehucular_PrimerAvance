using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;

namespace FlotaVehicular.Application.Interfaces;

public interface ICategoriaActivoService
{
    Task<Result<IEnumerable<CategoriaActivoListDto>>> GetAllAsync();
    Task<Result<CategoriaActivoDetailDto>> GetByIdAsync(int id);
    Task<Result<CategoriaActivoDetailDto>> AddAsync(CategoriaActivoCreateDto categoria);
    Task<Result<CategoriaActivoDetailDto>> UpdateAsync(int id, CategoriaActivoUpdateDto categoria);
    Task<Result<int>> DeleteAsync(int id);
}
