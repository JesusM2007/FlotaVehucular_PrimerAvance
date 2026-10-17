using FlotaVehicular.Infrastructure.Interfaces;
using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces;
{
    public interface  IProveedorRepository
    {
        //Async es para q se ejecute de forma asincrona
        //IEnumerable solo deja reccorer o leer
        Task<IEnumerable<Proveedor>> GetAllAsync();
        // El ? significa que puede devolver null si no existe
        Task<Proveedor?> GetByIdAsync(int id);
        Task<Proveedor?> AddAsync(Proveedor proveedor);
        void Update(Proveedor proveedor);
        void Delete(int id);
    }
}
