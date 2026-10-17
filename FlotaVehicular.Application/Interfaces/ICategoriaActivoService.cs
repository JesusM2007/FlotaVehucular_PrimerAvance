using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Interfaces
{
    public interface ICategoriaActivoService
    {
        Task<List<CategoriaActivo>> GetAllAsync();

        Task<CategoriaActivo?> GetByIdAsync(int id);

        Task<CategoriaActivo> AddAsync(CategoriaActivo categoria);

        Task<bool> UpdateAsync(CategoriaActivo categoria);

        Task<bool> DeleteAsync(int id);
    }
}
}
