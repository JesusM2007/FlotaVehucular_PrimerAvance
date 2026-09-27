using FlotaVehicular.Domain.Entities;

namespace FlotaVehicular.Application.Interfaces;

public interface IVehiculoService
{
    Task<IEnumerable<Vehiculo>> GetAllAsync();
    Task<Vehiculo?> GetByIdAsync(int id);
    Task<Vehiculo?> AddAsync(Vehiculo vehiculo);
    void Update(Vehiculo vehiculo);
    void Delete(int id);
}
