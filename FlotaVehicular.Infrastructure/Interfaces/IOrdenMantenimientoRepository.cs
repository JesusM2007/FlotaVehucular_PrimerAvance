using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface IOrdenMantenimientoRepository
    {
        Task<List<OrdenMantenimiento>> GetAllAsync();

        Task<OrdenMantenimiento?> GetByIdAsync(int id);

        Task<Vehiculo?> GetVehiculoAsync(int idVehiculo);

        Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento orden);
    }
}
