using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<Proveedor>> GetAllAsync();
        Task<Proveedor?> GetByIdAsync(int id);
        Task<Proveedor?> AddAsync(Proveedor proveedor);
        void Update(Proveedor proveedor);
        void Delete(int id);
    }
}
