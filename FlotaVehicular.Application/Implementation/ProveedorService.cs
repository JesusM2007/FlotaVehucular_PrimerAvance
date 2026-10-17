using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Implementation
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;

        public ProveedorService(IProveedorRepository repository)
        {
            _repository = repository;
        }

        //crea
        public async Task<Proveedor?> AddAsync(Proveedor proveedor)
        {
            return await _repository.AddAsync(proveedor);
        }

        //elimina
        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public async Task<IEnumerable<Proveedor>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }


        public async Task<Proveedor?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }


        public void Update(Proveedor proveedor)
        {
            _repository.Update(proveedor);
        }
    }
}
