using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Application.Implementation;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _repository;

    public VehiculoService(IVehiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Vehiculo?> AddAsync(Vehiculo vehiculo)
    {
        return await _repository.AddAsync(vehiculo);
    }

    public void Delete(int id)
    {
        _repository.Delete(id);
    }

    public async Task<IEnumerable<Vehiculo>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Vehiculo?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public void Update(Vehiculo vehiculo)
    {
        _repository.Update(vehiculo);
    }
}
