using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Implementation
{
    public class TecnicoService : ITecnicoService
    {
        private readonly ITecnicoRepository _repository;

        public TecnicoService(ITecnicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Tecnico>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Tecnico?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Tecnico?> AddAsync(Tecnico tecnico)
        {
            return await _repository.AddAsync(tecnico);
        }

        public void Update(Tecnico tecnico)
        {
            _repository.Update(tecnico);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
