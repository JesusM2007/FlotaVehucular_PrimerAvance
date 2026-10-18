using FlotaVehicular.Application.DTO;
namespace FlotaVehicular.Application.Interfaces;

public interface IVehiculoService
{
    Task<List<VehiculoListDto>> GetAllAsync(VehiculoFiltroDto filtro);
    Task<VehiculoDetailDto> GetByIdAsync(int id);
    Task<VehiculoDetailDto> AddAsync(VehiculoCreateDto dto);
    Task<VehiculoDetailDto> UpdateAsync(int id, VehiculoUpdateDto dto);
    Task DeleteAsync(int id);
    Task<VehiculoDetailDto> ChangeStateAsync(int id, VehiculoEstadoDto dto);
    Task<VehiculoDetailDto> UploadImageAsync(int id, Stream content, string fileName);
}
