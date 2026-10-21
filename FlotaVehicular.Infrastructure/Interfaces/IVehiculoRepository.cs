using FlotaVehicular.Domain.Entities;
namespace FlotaVehicular.Infrastructure.Interfaces;

public interface IVehiculoRepository
{
    Task<List<Vehiculo>> GetAllAsync(int? idCategoria, string? estado);
    Task<Vehiculo?> GetByIdAsync(int id);
    Task<Vehiculo> AddAsync(Vehiculo vehiculo);
    Task UpdateAsync(Vehiculo vehiculo);
    Task<bool> CategoriaExisteAsync(int id);
    Task<bool> CodigoExisteAsync(string codigo, int? excluirId = null);
    Task<bool> PlacaExisteAsync(string placa, int? excluirId = null);
    Task<bool> TryDeactivateAsync(int id, byte[] version);
    Task<bool> TryChangeStateAsync(int id, byte[] version, string estado);
}
