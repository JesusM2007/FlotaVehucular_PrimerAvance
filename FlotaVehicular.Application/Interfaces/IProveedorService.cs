using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Interfaces
{
    public interface IProveedorService
    {
        Task<Result<IEnumerable<ProveedorListDto>>> GetAllAsync();
        Task<Result<ProveedorDetailDto>?> GetByIdAsync(int id);
        Task<Result<ProveedorDetailDto>?> AddAsync(ProveedorDto dto);
        Task<Result<ProveedorDetailDto>?> UpdateAsync(int id, ProveedorUpdateDto dto);
        Task<Result<int>> DeleteAsync(int id);
    }
}
