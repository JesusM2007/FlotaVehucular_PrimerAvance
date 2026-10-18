using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Interfaces
{
    public interface ICategoriaActivoRepository
    {
        Task<List<CategoriaActivoConsulta>> GetAllAsync();

        Task<CategoriaActivoConsulta?> GetByIdAsync(int id);

        Task<CategoriaActivo> AddAsync(CategoriaActivo categoria);

        Task<bool> UpdateAsync(CategoriaActivo categoria);

        Task<bool> DeleteAsync(int id);

        Task<bool> ExisteNombreAsync(
            string nombre, int? excluirId = null);

        Task<bool> TieneVehiculosAsync(int idCategoria);
    }
}
