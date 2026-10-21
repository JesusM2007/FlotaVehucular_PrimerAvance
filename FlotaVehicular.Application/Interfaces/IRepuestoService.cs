using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Interfaces
{
    public interface IRepuestoService
    {
        Task<Result<IEnumerable<RepuestoListDto>>> GetAllAsync(bool soloStockBajo = false);
        Task<Result<RepuestoDetailDto>> GetByIdAsync(int id);
        Task<Result<RepuestoDetailDto>> AddAsync(RepuestoDto dto);
        Task<Result<RepuestoDetailDto>> UpdateAsync(int id, RepuestoUpdateDto dto);
        Task<Result<int>> DeleteAsync(int id);
    }
}
