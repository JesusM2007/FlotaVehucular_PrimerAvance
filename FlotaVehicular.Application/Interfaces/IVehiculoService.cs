using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
namespace FlotaVehicular.Application.Interfaces;

public interface IVehiculoService
{
    Task<Result<IEnumerable<VehiculoListDto>>> GetAllAsync(VehiculoFiltroDto filtro);
    Task<Result<VehiculoDetailDto>> GetByIdAsync(int id);
    Task<Result<VehiculoDetailDto>> AddAsync(VehiculoCreateDto dto);
    Task<Result<VehiculoDetailDto>> UpdateAsync(int id, VehiculoUpdateDto dto);
    Task<Result<int>> DeleteAsync(int id);
    Task<Result<VehiculoDetailDto>> ChangeStateAsync(int id, VehiculoEstadoDto dto);
    Task<Result<VehiculoDetailDto>> UploadImageAsync(int id, Stream content, string fileName);
}
