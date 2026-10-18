using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace FlotaVehicular.Infrastructure.Implementation;

public class VehiculoRepository(AppDbContext context) : IVehiculoRepository
{
    public Task<List<VehiculoConsulta>> GetAllAsync(int? idCategoria, string? estado) =>
        context.Vehiculo.AsNoTracking().Include(v => v.Categoria)
            .Where(v => (!idCategoria.HasValue || v.IdCategoria == idCategoria) && (estado == null || v.Estado == estado))
            .OrderBy(v => v.Codigo)
            .Select(v => new VehiculoConsulta { Vehiculo = v, CantidadOrdenes = v.Ordenes.Count() }).ToListAsync();

    public Task<VehiculoConsulta?> GetByIdAsync(int id) =>
        context.Vehiculo.AsNoTracking().Where(v => v.IdVehiculo == id)
            .Include(v => v.Categoria).Include(v => v.Ordenes)
            .Select(v => new VehiculoConsulta { Vehiculo = v, CantidadOrdenes = v.Ordenes.Count() }).FirstOrDefaultAsync();

    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo)
    {
        context.Vehiculo.Add(vehiculo);
        await context.SaveChangesAsync();
        return vehiculo;
    }

    public async Task UpdateAsync(Vehiculo vehiculo)
    {
        context.Entry(vehiculo).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public Task<bool> CategoriaExisteAsync(int id) => context.CategoriaActivo.AnyAsync(c => c.IdCategoria == id);
    public Task<bool> CodigoExisteAsync(string codigo, int? excluirId = null) =>
        context.Vehiculo.AnyAsync(v => v.Codigo.ToUpper() == codigo && (!excluirId.HasValue || v.IdVehiculo != excluirId));
    public Task<bool> PlacaExisteAsync(string placa, int? excluirId = null) =>
        context.Vehiculo.AnyAsync(v => v.Placa.ToUpper() == placa && (!excluirId.HasValue || v.IdVehiculo != excluirId));

    // Las condiciones y la escritura son una única sentencia, sin ventana entre revisar y cambiar.
    public async Task<bool> TryDeactivateAsync(int id, byte[] version) =>
        await context.Vehiculo.Where(v => v.IdVehiculo == id && v.RowVersion == version && !v.Ordenes.Any())
            .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.Activo, false).SetProperty(v => v.Estado, "Dado de Baja")) == 1;

    public async Task<bool> TryChangeStateAsync(int id, byte[] version, string estado) =>
        await context.Vehiculo.Where(v => v.IdVehiculo == id && v.RowVersion == version &&
            !v.Ordenes.Any(o => o.EstadoActual != "Cerrada" && o.EstadoActual != "Cancelada" && o.EstadoActual != "Rechazada"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.Estado, estado)
                .SetProperty(v => v.Activo, estado != "Dado de Baja")) == 1;
}
