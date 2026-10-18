using FlotaVehicular.Application.DTO;

namespace FlotaVehicular.Application.Interfaces;

public interface ICategoriaActivoService
{
    Task<List<CategoriaActivoListDto>> GetAllAsync();
    Task<CategoriaActivoDetailDto> GetByIdAsync(int id);
    Task<CategoriaActivoDetailDto> AddAsync(CategoriaActivoCreateDto categoria);
    Task<CategoriaActivoDetailDto> UpdateAsync(int id, CategoriaActivoUpdateDto categoria);
    Task DeleteAsync(int id);
}
