using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface IRepuestoRepository
    {
        Task<IEnumerable<Repuesto>> GetAllAsync();
        Task<Repuesto?> GetByIdAsync(int id);
        Task<Repuesto?> AddAsync(Repuesto repuesto);
        void Update(Repuesto repuesto);
        void Delete(int id);
    }
}
