using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Interfaces;

public interface IOrdenMantenimientoService
{
    Task<Result<IEnumerable<OrdenMantenimientoListDto>>> GetAllAsync();

    Task<Result<OrdenMantenimientoDetailDto>> GetByIdAsync(int id);

    Task<Result<OrdenMantenimientoDetailDto>> AddAsync(OrdenMantenimientoDto dto);
}