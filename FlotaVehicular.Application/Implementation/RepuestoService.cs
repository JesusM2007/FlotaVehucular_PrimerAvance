using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Implementation
{
    public class RepuestoService : IRepuestoService
    {
        private readonly IRepuestoRepository _repository;

        public RepuestoService(IRepuestoRepository repository)
        {
            _repository = repository;
        }

        //getall
        public async Task<IEnumerable<Repuesto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        //get by id
        public async Task<Repuesto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        //create
        public async Task<Repuesto?> AddAsync(Repuesto repuesto)
        {
            return await _repository.AddAsync(repuesto);
        }

        //update
        public void Update(Repuesto repuesto)
        {
            _repository.Update(repuesto);
        }

        //Delete
        public void Delete(int id)
        {
            _repository.Delete(id);
        }


    }
}
