using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface IRepuestoRepository
    {
        Task<List<Repuesto>> GetAllAsync(bool soloStockBajo = false);
        Task<Repuesto?> GetByIdAsync(int id);
        Task<Repuesto?> GetForUpdateAsync(int id);
        Task<bool> ExisteCodigoAsync(string codigo, int? excluirId = null);
        Task<List<int>> GetProveedoresActivosAsync(IEnumerable<int> ids);
        Task AddAsync(Repuesto repuesto);
        void RemoveLinks(IEnumerable<RepuestoProveedor> links);
        Task SaveChangesAsync();
    }
}
