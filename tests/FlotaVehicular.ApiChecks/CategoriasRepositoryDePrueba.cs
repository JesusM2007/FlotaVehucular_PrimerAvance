using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.ApiChecks;

// Solo para las pruebas HTTP: nunca se registra en la API de producción.
internal sealed class CategoriasRepositoryDePrueba : ICategoriaActivoRepository
{
    private readonly Dictionary<int, CategoriaActivo> _categorias = new();
    private int _siguiente = 1;
    public bool FallarConsulta { get; set; }

    public Task<List<CategoriaActivoConsulta>> GetAllAsync()
    {
        if (FallarConsulta) throw new InvalidOperationException("DETALLE_INTERNO_PRIVADO");
        return Task.FromResult(_categorias.Values.OrderBy(c => c.IdCategoria).Select(Consultar).ToList());
    }

    public Task<CategoriaActivoConsulta?> GetByIdAsync(int id) =>
        Task.FromResult(_categorias.TryGetValue(id, out var categoria) ? Consultar(categoria) : null);

    public Task<CategoriaActivo> AddAsync(CategoriaActivo categoria)
    {
        categoria.IdCategoria = _siguiente++;
        _categorias.Add(categoria.IdCategoria, categoria);
        return Task.FromResult(categoria);
    }

    public Task<bool> UpdateAsync(CategoriaActivo categoria)
    {
        _categorias[categoria.IdCategoria] = categoria;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) => Task.FromResult(_categorias.Remove(id));

    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null) =>
        Task.FromResult(_categorias.Values.Any(c => c.IdCategoria != excluirId &&
            string.Equals(c.Nombre, nombre.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<bool> TieneVehiculosAsync(int idCategoria) =>
        Task.FromResult(_categorias.TryGetValue(idCategoria, out var categoria) && categoria.Vehiculos.Any());

    public void AsociarVehiculo(int id) => _categorias[id].Vehiculos.Add(new Vehiculo
    {
        IdVehiculo = 10, IdCategoria = id, Codigo = "BUS-010", Marca = "Mercedes-Benz",
        Modelo = "Sprinter", Placa = "BUS010", Estado = "Operativo", Nombre = "Mercedes-Benz Sprinter (BUS010)"
    });

    private static CategoriaActivoConsulta Consultar(CategoriaActivo categoria) => new()
    {
        Categoria = categoria,
        CantidadVehiculos = categoria.Vehiculos.Count
    };
}
