using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface ITecnicoRepository
    {
        Task<IEnumerable<Tecnico>> GetAllAsync();
        Task<Tecnico?> GetByIdAsync(int id);
        Task<Tecnico?> AddAsync(Tecnico tecnico);
        void Update(Tecnico tecnico);
        void Delete(int id);
    }
}
