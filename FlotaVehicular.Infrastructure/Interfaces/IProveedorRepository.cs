using FlotaVehicular.Infrastructure.Interfaces;
using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface  IProveedorRepository
    {
        //Async es para q se ejecute de forma asincrona
        Task<List<Proveedor>> GetAllAsync();
        // El ? significa que puede devolver null si no existe
        Task<Proveedor?> GetByIdAsync(int id);
        Task AddAsync(Proveedor proveedor);
        Task UpdateAsync(Proveedor proveedor);
        Task DeleteAsync(int id);
        Task<bool> TieneRepuestosAsync(int id);
    }
}
